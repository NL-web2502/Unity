using TMPro;
using UnityEngine;

public class BowlingHUD : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI frameText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private TextMeshProUGUI pinsText;

    public void UpdateHUD(int score, int frame, int roll, int pinsDown)
    {
        if (scoreText != null)
            scoreText.text = $"Счёт: {score}";

        if (frameText != null)
            frameText.text = $"Фрейм: {Mathf.Min(frame, 10)}/10 | Бросок: {roll}";

        if (pinsText != null)
            pinsText.text = $"Сбито: {pinsDown}";
    }

    public void ShowMessage(string message, float duration = 2f)
    {
        if (messageText == null)
            return;

        CancelInvoke(nameof(ClearMessage));
        messageText.text = message;

        if (duration > 0f)
            Invoke(nameof(ClearMessage), duration);
    }

    public void ShowGameOver(int finalScore)
    {
        if (messageText == null)
            return;

        CancelInvoke(nameof(ClearMessage));
        messageText.text = $"ИГРА ОКОНЧЕНА! Счёт: {finalScore}\nНажмите R для новой игры";
    }

    public void ClearMessage()
    {
        if (messageText != null)
            messageText.text = "";
    }
}
