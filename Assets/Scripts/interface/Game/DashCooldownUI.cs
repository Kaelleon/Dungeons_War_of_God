using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DashCooldownUI : MonoBehaviour
{
    [SerializeField] private PlayerDash dash;
    [SerializeField] private Image icon;
    [SerializeField] private Image cooldownOverlay;  // Filled, Radial 360, negro semitransparente
    [SerializeField] private TMP_Text cooldownText;
    [SerializeField] private Color readyColor = Color.white;
    [SerializeField] private Color cooldownColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private void Update()
    {
        float remaining = dash.CooldownRemaining;
        bool onCooldown = remaining > 0f;

        icon.color = onCooldown ? cooldownColor : readyColor;
        cooldownOverlay.fillAmount = onCooldown ? remaining / dash.Cooldown : 0f;

        if (!onCooldown) cooldownText.text = "";
        else if (remaining >= 1f) cooldownText.text = Mathf.CeilToInt(remaining).ToString();
        else cooldownText.text = remaining.ToString("0.0", CultureInfo.InvariantCulture);
    }
}