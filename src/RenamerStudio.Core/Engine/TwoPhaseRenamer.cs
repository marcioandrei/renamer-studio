// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using RenamerStudio.Core.Models;

namespace RenamerStudio.Core.Engine;

public sealed class RenameExecutionResult
{
    public bool Success { get; init; }
    public int RenamedCount { get; init; }
    public string? ErrorMessage { get; init; }
    public bool RollbackAttempted { get; init; }
    public bool RollbackSucceeded { get; init; }
    public BatchHistoryRecord? HistoryRecord { get; init; }
}

/// <summary>
/// Executa renomeações em duas fases (Original -> Temporário -> Final) com rollback automático
/// em caso de qualquer erro (arquivo aberto, falta de permissão etc.).
/// Suporta trocas cíclicas (A ↔ B) e alteração apenas de maiúsculas/minúsculas no Windows.
/// </summary>
public static class TwoPhaseRenamer
{
    public static RenameExecutionResult Execute(
        IReadOnlyList<PreviewItem> previewItems,
        string rootFolder)
    {
        var pending = previewItems
            .Where(i => i.Entry.IsIncluded && i.HasChange && i.Status is PreviewStatus.WillRename or PreviewStatus.Warning)
            .Select(i => new RenameOperationItem(i.Entry.FullPath, i.TargetFullPath, i.Entry.IsDirectory))
            .ToList();

        if (pending.Count == 0)
        {
            return new RenameExecutionResult
            {
                Success = true,
                RenamedCount = 0
            };
        }

        // Ordena por profundidade decrescente: arquivos e subpastas mais profundos são renomeados
        // antes de pastas pai, evitando invalidar caminhos de filhos.
        var ordered = OrderDeepestFirst(pending);
        return ExecuteOperations(ordered, rootFolder, isUndo: false);
    }

    public static RenameExecutionResult Undo(BatchHistoryRecord record)
    {
        if (record.Operations.Count == 0)
        {
            return new RenameExecutionResult
            {
                Success = true,
                RenamedCount = 0
            };
        }

        // Reverte a direção: NewFullPath -> OriginalFullPath
        // Nota: se uma pasta pai foi renomeada DEPOIS dos filhos na ida, na volta a pasta pai
        // ainda está com NewFullPath, então o caminho dos filhos no disco hoje tem o prefixo da pasta pai
        // OU cada operação foi gravada com os caminhos exatos no momento em que ocorreu!
        // Como na ida ordenamos filhos primeiro (quando a pasta pai ainda tinha o nome original),
        // na volta executamos em ordem INVERSA (pasta pai primeiro -> depois filhos), garantindo caminhos exatos!
        var reversed = new List<RenameOperationItem>(record.Operations.Count);
        for (int i = record.Operations.Count - 1; i >= 0; i--)
        {
            var op = record.Operations[i];
            reversed.Add(new RenameOperationItem(op.NewFullPath, op.OriginalFullPath, op.IsDirectory));
        }

        // Pré-checagem: todos os itens atuais existem?
        var batchSources = new HashSet<string>(reversed.Select(o => o.OriginalFullPath), StringComparer.OrdinalIgnoreCase);

        // Para checar corretamente quando há pastas + filhos, se não houver pastas renomeadas podemos pré-validar todos
        bool hasDirRenames = reversed.Any(o => o.IsDirectory);
        if (!hasDirRenames)
        {
            foreach (var op in reversed)
            {
                if (!File.Exists(op.OriginalFullPath))
                {
                    return new RenameExecutionResult
                    {
                        Success = false,
                        ErrorMessage = $"Não foi possível desfazer: o arquivo \"{Path.GetFileName(op.OriginalFullPath)}\" não foi encontrado."
                    };
                }

                bool samePathDifferentCase = string.Equals(op.OriginalFullPath, op.NewFullPath, StringComparison.OrdinalIgnoreCase);
                if (!samePathDifferentCase && !batchSources.Contains(op.NewFullPath) && (File.Exists(op.NewFullPath) || Directory.Exists(op.NewFullPath)))
                {
                    return new RenameExecutionResult
                    {
                        Success = false,
                        ErrorMessage = $"Não foi possível desfazer: já existe um arquivo com o nome original \"{Path.GetFileName(op.NewFullPath)}\"."
                    };
                }
            }
        }

        return ExecuteOperations(reversed, record.RootFolder, isUndo: true);
    }

    private static RenameExecutionResult ExecuteOperations(
        List<RenameOperationItem> operations,
        string rootFolder,
        bool isUndo)
    {
        // Agrupa em ondas por diretório pai para lidar corretamente quando pastas pai também mudam de nome.
        // No caso comum (apenas arquivos ou mesma hierarquia), tudo roda numa única transação de 2 fases.
        bool hasDirectoryRenames = operations.Any(o => o.IsDirectory);
        if (!hasDirectoryRenames)
        {
            return ExecuteAtomicBatch(operations, rootFolder, isUndo);
        }

        // Com pastas + filhos: executa sequencialmente por profundidade preservando atomicidade com rollback global
        var executed = new List<(string From, string To, bool IsDirectory)>();
        var groupsByDir = new List<List<RenameOperationItem>>();
        foreach (var op in operations)
        {
            string dir = Path.GetDirectoryName(op.OriginalFullPath) ?? string.Empty;
            if (groupsByDir.Count == 0 ||
                !string.Equals(Path.GetDirectoryName(groupsByDir[^1][0].OriginalFullPath), dir, StringComparison.OrdinalIgnoreCase) ||
                groupsByDir[^1][0].IsDirectory != op.IsDirectory)
            {
                groupsByDir.Add(new List<RenameOperationItem> { op });
            }
            else
            {
                groupsByDir[^1].Add(op);
            }
        }

        try
        {
            foreach (var batch in groupsByDir)
            {
                var stepResult = ExecuteAtomicBatch(batch, rootFolder, isUndo);
                if (!stepResult.Success)
                {
                    bool rollbackOk = RollbackCompletedSteps(executed);
                    return new RenameExecutionResult
                    {
                        Success = false,
                        ErrorMessage = stepResult.ErrorMessage,
                        RollbackAttempted = true,
                        RollbackSucceeded = rollbackOk && stepResult.RollbackSucceeded
                    };
                }

                foreach (var op in batch)
                    executed.Add((op.OriginalFullPath, op.NewFullPath, op.IsDirectory));
            }

            return new RenameExecutionResult
            {
                Success = true,
                RenamedCount = operations.Count,
                HistoryRecord = isUndo
                    ? null
                    : new BatchHistoryRecord
                    {
                        ExecutedAt = DateTime.Now,
                        RootFolder = rootFolder,
                        Operations = operations
                    }
            };
        }
        catch (Exception ex)
        {
            bool rollbackOk = RollbackCompletedSteps(executed);
            return new RenameExecutionResult
            {
                Success = false,
                ErrorMessage = ex.Message,
                RollbackAttempted = true,
                RollbackSucceeded = rollbackOk
            };
        }
    }

    private static RenameExecutionResult ExecuteAtomicBatch(
        List<RenameOperationItem> operations,
        string rootFolder,
        bool isUndo)
    {
        var phase1Moves = new List<(string Original, string Temp, string Target, bool IsDirectory)>(operations.Count);
        var phase2Done = new List<(string Temp, string Target, bool IsDirectory)>(operations.Count);

        try
        {
            // Fase 1: mover tudo para nomes temporários únicos na mesma pasta
            foreach (var op in operations)
            {
                string dir = Path.GetDirectoryName(op.OriginalFullPath) ?? string.Empty;
                string tempPath = CreateUniqueTempPath(dir);
                MoveEntry(op.OriginalFullPath, tempPath, op.IsDirectory);
                phase1Moves.Add((op.OriginalFullPath, tempPath, op.NewFullPath, op.IsDirectory));
            }

            // Fase 2: mover de temporários para os nomes finais
            foreach (var move in phase1Moves)
            {
                MoveEntry(move.Temp, move.Target, move.IsDirectory);
                phase2Done.Add((move.Temp, move.Target, move.IsDirectory));
            }

            return new RenameExecutionResult
            {
                Success = true,
                RenamedCount = operations.Count,
                HistoryRecord = isUndo
                    ? null
                    : new BatchHistoryRecord
                    {
                        ExecutedAt = DateTime.Now,
                        RootFolder = rootFolder,
                        Operations = operations
                    }
            };
        }
        catch (Exception ex)
        {
            bool rollbackOk = true;

            // Desfaz Fase 2 (Final -> Temp)
            for (int i = phase2Done.Count - 1; i >= 0; i--)
            {
                var done = phase2Done[i];
                try
                {
                    MoveEntry(done.Target, done.Temp, done.IsDirectory);
                }
                catch
                {
                    rollbackOk = false;
                }
            }

            // Desfaz Fase 1 (Temp -> Original)
            for (int i = phase1Moves.Count - 1; i >= 0; i--)
            {
                var moved = phase1Moves[i];
                try
                {
                    if (EntryExists(moved.Temp, moved.IsDirectory))
                        MoveEntry(moved.Temp, moved.Original, moved.IsDirectory);
                }
                catch
                {
                    rollbackOk = false;
                }
            }

            return new RenameExecutionResult
            {
                Success = false,
                ErrorMessage = ex.Message,
                RollbackAttempted = true,
                RollbackSucceeded = rollbackOk
            };
        }
    }

    private static bool RollbackCompletedSteps(List<(string From, string To, bool IsDirectory)> executed)
    {
        bool ok = true;
        for (int i = executed.Count - 1; i >= 0; i--)
        {
            var step = executed[i];
            try
            {
                string dir = Path.GetDirectoryName(step.To) ?? string.Empty;
                string temp = CreateUniqueTempPath(dir);
                MoveEntry(step.To, temp, step.IsDirectory);
                MoveEntry(temp, step.From, step.IsDirectory);
            }
            catch
            {
                ok = false;
            }
        }
        return ok;
    }

    private static List<RenameOperationItem> OrderDeepestFirst(List<RenameOperationItem> items)
    {
        return items
            .OrderByDescending(i => CountPathDepth(i.OriginalFullPath))
            .ThenBy(i => i.IsDirectory ? 1 : 0) // arquivos antes de pastas no mesmo nível
            .ToList();
    }

    private static int CountPathDepth(string path) =>
        path.Count(c => c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar);

    private static string CreateUniqueTempPath(string directory)
    {
        string path;
        do
        {
            path = Path.Combine(directory, $".__renamer_tmp_{Guid.NewGuid():N}__");
        } while (File.Exists(path) || Directory.Exists(path));
        return path;
    }

    private static void MoveEntry(string source, string destination, bool isDirectory)
    {
        if (isDirectory)
            Directory.Move(source, destination);
        else
            File.Move(source, destination);
    }

    private static bool EntryExists(string path, bool isDirectory) =>
        isDirectory ? Directory.Exists(path) : File.Exists(path);
}
