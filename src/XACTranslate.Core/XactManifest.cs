using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XACTranslate.Core;

public sealed record XactManifest
{
    public GlobalSettingsMeta? GlobalSettings { get; init; }
    public Dictionary<string, SoundBankMeta> SoundBanks { get; init; } = new(StringComparer.Ordinal);
    public Dictionary<string, WaveBankMeta> WaveBanks { get; init; } = new(StringComparer.Ordinal);

    public static bool TryGetValueIgnoreCaseFallback<T>(
    this IDictionary<string, T> dict,
    string key,
    [MaybeNullWhen(false)] out T value)
    {
        if (dict.TryGetValue(key, out value))
            return true;

        foreach (var kvp in dict)
        {
            if (string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                value = kvp.Value;
                return true;
            }
        }

        value = default;
        return false;
    }
}


public sealed record GlobalSettingsMeta(
    ushort ContentVersion,
    ushort FormatVersion);

public sealed record SoundBankMeta(
    ushort ContentVersion,
    ushort FormatVersion);

public sealed record WaveBankMeta(
    uint FormatVersion);

//public static string GetUniqueFileName(string baseName, string extension, HashSet<string> usedNames)
//{
//    string candidate = baseName;
//    int counter = 2;

//    while (!usedNames.Add(candidate))
//    {
//        candidate = $"{baseName}{counter}";
//        counter++;
//    }

//    return $"{candidate}{extension}";
//}