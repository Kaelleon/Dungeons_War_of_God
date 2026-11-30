using System.Text;
using TMPro;
using UnityEngine;

public class RecordsPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text listText;
    [SerializeField] private TMP_Text emptyText;  

    public void Refresh()
    {
        ScoreTable table = HighScoreService.Load();
        emptyText.gameObject.SetActive(table.entries.Count == 0);

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < table.entries.Count; i++)
        {
            ScoreEntry e = table.entries[i];
            sb.AppendLine($"{i + 1}.  {e.playerName}<pos=70%>{e.score:N0}");
        }
        listText.text = sb.ToString();
    }
}