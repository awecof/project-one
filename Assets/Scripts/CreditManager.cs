using TMPro;
using UnityEngine;

public class CreditManager : MonoBehaviour
{
    public GameObject creditPanel;
    public TextMeshProUGUI creditText;

    private string[] attributionTexts = {
        "vividly by skylar.mianlind -- https://freesound.org/s/639756/ -- License: Attribution 4.0",
        "just a dream by skylar.mianlind -- https://freesound.org/s/640680/ -- License: Attribution 4.0",
        "content isolation by skylar.mianlind -- https://freesound.org/s/641058/ -- License: Attribution 4.0"
    };

    public void ToggleCreditPanel()
    {
        creditPanel.SetActive(!creditPanel.activeSelf);
    }

    public void DisplayCredits()
    {
        if (attributionTexts == null || creditText.text != "CREDIT") return;

        creditText.text = "<b>AUDIO ATTRIBUTION</b>\n\n";

        foreach (var audioAttribution in attributionTexts)
        {
            creditText.text += audioAttribution + "\n";
        }
    }
}
