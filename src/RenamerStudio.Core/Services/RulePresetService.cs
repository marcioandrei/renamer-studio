// Copyright (c) 2026 Prof. Dr Márcio Andrei Guimarães. Todos os direitos reservados.

using System.Text.Json;
using System.Xml.Linq;
using RenamerStudio.Core.Rules;

namespace RenamerStudio.Core.Services;

public sealed class RulePresetFile
{
    public int FormatVersion { get; set; } = 2;
    public string Application { get; set; } = "Renamer-Studio";
    public bool ProtectExtension { get; set; } = true;
    public List<RenameRule> Rules { get; set; } = new();
}

/// <summary>
/// Salva e carrega conjuntos de regras (.regras) em JSON, mantendo compatibilidade
/// de leitura com arquivos XML gerados pela versão 1.2 do RenomeadorLote.
/// </summary>
public static class RulePresetService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static string GetDefaultPresetsDirectory()
    {
        try
        {
            string local = Path.Combine(AppContext.BaseDirectory, "Conjuntos de regras");
            Directory.CreateDirectory(local);
            return local;
        }
        catch
        {
            string docs = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Renamer-Studio",
                "Conjuntos de regras");
            Directory.CreateDirectory(docs);
            return docs;
        }
    }

    public static void Save(string filePath, bool protectExtension, IEnumerable<RenameRule> rules)
    {
        var preset = new RulePresetFile
        {
            FormatVersion = 2,
            Application = "Renamer-Studio",
            ProtectExtension = protectExtension,
            Rules = rules.Select(r => r.Clone()).ToList()
        };

        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        string json = JsonSerializer.Serialize(preset, JsonOptions);
        File.WriteAllText(filePath, json, System.Text.Encoding.UTF8);
    }

    public static RulePresetFile Load(string filePath)
    {
        string content = File.ReadAllText(filePath, System.Text.Encoding.UTF8).TrimStart('\uFEFF', ' ', '\t', '\r', '\n');

        if (content.StartsWith('<'))
        {
            return ParseLegacyXmlV12(content);
        }

        var loaded = JsonSerializer.Deserialize<RulePresetFile>(content, JsonOptions);
        return loaded ?? new RulePresetFile();
    }

    /// <summary>
    /// Importador compatível com arquivos XML ".regras" gerados na v1.2.
    /// Aceita nomes de elementos e atributos comuns do XmlSerializer do .NET Framework.
    /// </summary>
    private static RulePresetFile ParseLegacyXmlV12(string xmlContent)
    {
        var doc = XDocument.Parse(xmlContent);
        var root = doc.Root ?? throw new InvalidDataException("Arquivo XML vazio.");

        bool protectExt = ReadBool(root, ["NaoAlterarExtensao", "ProtectExtension", "ProtegerExtensao"], true);
        var rules = new List<RenameRule>();

        var ruleElements = root.Descendants()
            .Where(e => e.Name.LocalName.Equals("Regra", StringComparison.OrdinalIgnoreCase) ||
                        e.Name.LocalName.Equals("Rule", StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var el in ruleElements)
        {
            string tipo = ReadString(el, ["Tipo", "Type", "Kind"]).ToLowerInvariant();
            bool fromEnd = ReadBool(el, ["ContarDoFim", "DoFim", "FromEnd", "CountFromEnd"], false);

            switch (tipo)
            {
                case "posicao":
                case "porposicao":
                case "position":
                    rules.Add(new PositionRule
                    {
                        StartPosition = ReadInt(el, ["Inicio", "De", "Start", "StartPosition"], 1),
                        EndPosition = ReadInt(el, ["Fim", "Ate", "End", "EndPosition"], 1),
                        ReplaceWith = ReadString(el, ["SubstituirPor", "Texto", "ReplaceWith"]),
                        CountFromEnd = fromEnd
                    });
                    break;

                case "trocar":
                case "trocartexto":
                case "replace":
                    rules.Add(new ReplaceRule
                    {
                        SearchText = ReadString(el, ["Procurar", "De", "Find", "SearchText"]),
                        ReplaceWith = ReadString(el, ["TrocarPor", "Para", "SubstituirPor", "ReplaceWith"]),
                        CaseSensitive = ReadBool(el, ["DiferenciarMaiusculas", "CaseSensitive"], false)
                    });
                    break;

                case "inserir":
                case "insert":
                    rules.Add(new InsertRule
                    {
                        TextToInsert = ReadString(el, ["Texto", "Text", "TextToInsert"]),
                        PositionMode = ParsePositionMode(ReadString(el, ["Onde", "Modo", "PositionMode"])),
                        Position = ReadInt(el, ["Posicao", "Position"], 1),
                        CountFromEnd = fromEnd
                    });
                    break;

                case "espacos":
                case "espaco":
                case "space":
                case "removerespacos":
                case "substituirespacos":
                case "inserirespaco":
                case "removerespacoposicao":
                    rules.Add(ParseLegacySpaceRule(el, tipo, fromEnd));
                    break;

                case "numeracao":
                case "numerar":
                case "numbering":
                    rules.Add(new NumberingRule
                    {
                        StartNumber = ReadInt(el, ["ComecarEm", "Inicio", "StartNumber"], 1),
                        Step = ReadInt(el, ["Passo", "Step"], 1),
                        Digits = ReadInt(el, ["Digitos", "Digits"], 2),
                        Prefix = ReadString(el, ["Antes", "TextoAntes", "Prefix"]),
                        Suffix = ReadString(el, ["Depois", "TextoDepois", "Suffix"]),
                        PositionMode = ParsePositionMode(ReadString(el, ["Onde", "Modo", "PositionMode"])),
                        Position = ReadInt(el, ["Posicao", "Position"], 1),
                        CountFromEnd = fromEnd
                    });
                    break;
            }
        }

        return new RulePresetFile
        {
            FormatVersion = 1,
            Application = "RenomeadorLote v1.2 (importado)",
            ProtectExtension = protectExt,
            Rules = rules
        };
    }

    private static SpaceRule ParseLegacySpaceRule(XElement el, string tipo, bool fromEnd)
    {
        string sub = ReadString(el, ["Acao", "Subtipo", "Action", "Modo"]).ToLowerInvariant();
        if (string.IsNullOrEmpty(sub)) sub = tipo;

        SpaceAction action = sub switch
        {
            "substituir" or "substituirespacos" or "replace" or "replacewith" => SpaceAction.ReplaceWith,
            "inserir" or "inserirespaco" or "insert" or "insertat" => SpaceAction.InsertAt,
            "removerposicao" or "removerespacoposicao" or "removeat" => SpaceAction.RemoveAt,
            _ => SpaceAction.RemoveAll
        };

        return new SpaceRule
        {
            Action = action,
            Replacement = ReadString(el, ["SubstituirPor", "Texto", "Replacement"], "_"),
            Position = ReadInt(el, ["Posicao", "Position"], 1),
            CountFromEnd = fromEnd
        };
    }

    private static InsertPositionMode ParsePositionMode(string raw)
    {
        return raw.ToLowerInvariant() switch
        {
            "fim" or "end" => InsertPositionMode.End,
            "posicao" or "apos" or "atposition" => InsertPositionMode.AtPosition,
            _ => InsertPositionMode.Start
        };
    }

    private static string ReadString(XElement parent, string[] names, string fallback = "")
    {
        foreach (string name in names)
        {
            var el = parent.Elements().FirstOrDefault(e => e.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (el is not null) return el.Value;

            var attr = parent.Attributes().FirstOrDefault(a => a.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (attr is not null) return attr.Value;
        }
        return fallback;
    }

    private static int ReadInt(XElement parent, string[] names, int fallback) =>
        int.TryParse(ReadString(parent, names), out int val) ? val : fallback;

    private static bool ReadBool(XElement parent, string[] names, bool fallback) =>
        bool.TryParse(ReadString(parent, names), out bool val) ? val : fallback;
}
