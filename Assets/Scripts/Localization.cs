using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// ЯЗЫКИ: английский, русский, казахский. Таблица — Resources/Localization.txt (через Tab: ключ, en, ru, kk).
// Ключ — английский текст. Localization.T("PLAY") → «ИГРАТЬ» / «ОЙНАУ». Выбранный язык хранится в save.json.
public static class Localization
{
    public static readonly string[] Codes = { "en", "ru", "kk" };
    public static readonly string[] Names = { "ENGLISH", "РУССКИЙ", "ҚАЗАҚША" };

    public static event Action Changed;   // язык сменили — LocalizedText обновляются

    static Dictionary<string, string[]> table;

    public static int Index
    {
        get
        {
            int i = Array.IndexOf(Codes, SaveSystem.Data.language);
            return i < 0 ? 0 : i;
        }
    }

    // перевод; нет строки в таблице — показываем ключ как есть
    public static string T(string key)
    {
        if (table == null) Load();
        if (string.IsNullOrEmpty(key) || !table.TryGetValue(key, out string[] row)) return key;
        string s = row[Index];
        return string.IsNullOrEmpty(s) ? key : s;
    }

    // следующий язык по кругу: EN → RU → KK → EN
    public static void Next()
    {
        SaveSystem.Data.language = Codes[(Index + 1) % Codes.Length];
        SaveSystem.Save();
        Changed?.Invoke();
    }

    static void Load()
    {
        table = new Dictionary<string, string[]>();
        TextAsset file = Resources.Load<TextAsset>("Localization");
        foreach (string line in file.text.Split('\n'))
        {
            string[] p = line.TrimEnd('\r').Split('\t');
            if (p.Length < 4 || p[0].StartsWith("#")) continue;
            table[p[0].Replace("\\n", "\n")] = new[] { p[1], p[2], p[3] }.Select(s => s.Replace("\\n", "\n")).ToArray();
        }
    }
}
