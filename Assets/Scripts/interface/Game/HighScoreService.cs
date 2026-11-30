using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
}

[Serializable]
public class ScoreTable
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}

public static class HighScoreService
{
    private const string TABLE_KEY = "DWG_HighScores_v2"; // v2: ahora solo nombre y puntaje
    private const string NAME_KEY = "DWG_LastPlayerName";

    public const int MaxEntries = 10;
    public const int MaxNameLength = 12;
    public const string DefaultName = "Jugador";

    public static string LastName
    {
        get => PlayerPrefs.GetString(NAME_KEY, DefaultName);
        set { PlayerPrefs.SetString(NAME_KEY, Clean(value)); PlayerPrefs.Save(); }
    }

    public static ScoreTable Load()
    {
        string json = PlayerPrefs.GetString(TABLE_KEY, "");
        if (string.IsNullOrEmpty(json)) return new ScoreTable();
        return JsonUtility.FromJson<ScoreTable>(json) ?? new ScoreTable();
    }

    public static int BestScore
    {
        get
        {
            ScoreTable table = Load();
            return table.entries.Count > 0 ? table.entries[0].score : 0;
        }
    }

    public static bool Qualifies(int score)
    {
        if (score <= 0) return false;
        ScoreTable table = Load();
        return table.entries.Count < MaxEntries || score > table.entries[table.entries.Count - 1].score;
    }

    // Guarda con el último nombre usado. Devuelve la posición (0 = primero) o -1 si no entró al top
    public static int Submit(int score)
    {
        if (!Qualifies(score)) return -1;

        ScoreTable table = Load();
        int index = table.entries.FindIndex(e => score > e.score); // en empate queda debajo
        if (index < 0) index = table.entries.Count;

        table.entries.Insert(index, new ScoreEntry { playerName = LastName, score = score });
        if (table.entries.Count > MaxEntries)
            table.entries.RemoveRange(MaxEntries, table.entries.Count - MaxEntries);

        Save(table);
        return index;
    }

    public static void Rename(int index, string newName)
    {
        ScoreTable table = Load();
        if (index < 0 || index >= table.entries.Count) return;

        string clean = Clean(newName);
        table.entries[index].playerName = clean;
        Save(table);
        LastName = clean;
    }

    private static void Save(ScoreTable table)
    {
        PlayerPrefs.SetString(TABLE_KEY, JsonUtility.ToJson(table));
        PlayerPrefs.Save();
    }

    private static string Clean(string name)
    {
        name = (name ?? "").Replace("<", "").Replace(">", "").Trim(); // evita etiquetas de TextMeshPro
        if (name.Length == 0) name = DefaultName;
        if (name.Length > MaxNameLength) name = name.Substring(0, MaxNameLength);
        return name;
    }
}