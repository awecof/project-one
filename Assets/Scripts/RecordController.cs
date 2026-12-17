using TMPro;
using UnityEngine;

public class RecordController : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject recordPanel;
    public TextMeshProUGUI recordText;

    private string[] gameModes =
    {

    };

    public void ToggleRecordPanel()
    {
        recordPanel.SetActive(!recordPanel.activeSelf);
    }

    public void DisplayRecords()
    {
        foreach (var mode in gameModes)
        {
            recordText.text += $"{mode}  ";
        }
        recordText.text += "\n\n";
    }
}
