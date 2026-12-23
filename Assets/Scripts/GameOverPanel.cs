using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>Result screen shown after a victory or a defeat.</summary>
public class GameOverPanel : UIPanel
{
    [Header("Result")]
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Color victoryColor = Color.cyan;
    [SerializeField] private Color defeatColor = Color.red;

    public void Show(bool victory, int score)
    {
        resultText.text = victory ? "VICTORY" : "DEFEAT";
        resultText.color = victory ? victoryColor : defeatColor;
        messageText.text = victory ? "The core is secure." : "The core has fallen.";
        finalScoreText.text = "0";

        DOVirtual.Int(0, score, 0.8f, value => finalScoreText.text = value.ToString())
            .SetDelay(0.25f)
            .SetUpdate(true)
            .SetLink(gameObject);

        Open();
    }
}
