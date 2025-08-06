using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text ScoreText;

    public GameObject GameOverPanel;

    public void SetScoreText(string txt)
    {
        ScoreText.text = txt;
    }

    public void ShowGameOverPanel(bool IsShow)
    {
        if (GameOverPanel)
        {
            GameOverPanel.SetActive(IsShow);
        }
    }
}
