using TMPro;
using UnityEngine;

public class PauseMenuUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] public EnemyBase playerStats;

    [Header("Core Stats UI")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text defenseText;

    [Header("Emotions UI")]
    [SerializeField] private TMP_Text emotionsText;

    private void OnEnable()
    {
        RefreshStatsUI();
    }

    public void RefreshStatsUI()
    {
        if (playerStats == null) return;

        if (healthText != null)
            healthText.text = $"HP: {playerStats.health} / {playerStats.maxHealth}";

        if (defenseText != null)
            defenseText.text = $"Defense: {playerStats.defense}";

        if (emotionsText != null)
        {
            emotionsText.text =
                $"Anger: {playerStats.anger}\n" +
                $"Sadness: {playerStats.sadness}\n" +
                $"Joy: {playerStats.joy}\n" +
                $"Love: {playerStats.love}\n" +
                $"Fear: {playerStats.fear}\n" +
                $"Surprise: {playerStats.surprise}";
        }
    }
}
