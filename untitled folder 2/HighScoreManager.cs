using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class HighScorePanelManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject highScoresPanel;

    public TMP_Text[] scoreTexts;

    public void ShowHighScores()
    {
        mainMenuPanel.SetActive(false);
        highScoresPanel.SetActive(true);

       // LoadScoresIntoPanel();
    }

    public void BackToMenu()
    {
        highScoresPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

/*
    void LoadScoresIntoPanel()
    {
        List<int> scores = HighScoreManager.LoadScores();

        for (int i = 0; i < scoreTexts.Length; i++)
        {
            if (i < scores.Count)
                scoreTexts[i].text = (i + 1) + ". " + scores[i];
            else
                scoreTexts[i].text = (i + 1) + ". ---";
        }
    }*/
}


