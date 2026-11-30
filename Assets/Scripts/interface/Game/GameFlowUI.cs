using System.Collections;
using System;                    
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameFlowUI : MonoBehaviour
{
    [Header("Intro")]
    [SerializeField] private CanvasGroup introGroup;
    [SerializeField] private TextMeshProUGUI introTitleText;  
    [SerializeField] private TextMeshProUGUI countdownText;

    [Header("Pausa")]
    [SerializeField] private GameObject pausePanel;

    [Header("Game Over")]
    [SerializeField] private CanvasGroup gameOverGroup;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private GameObject newRecordLabel;
    [SerializeField] private TextMeshProUGUI statsText;

    [Header("Controles (antes de la cuenta regresiva)")]
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private float controlsSeconds = 6f;
    [SerializeField] private float controlsMinSeconds = 1.5f;

    [Header("Nombre del récord (Game Over)")]
    [SerializeField] private GameObject nameRoot;
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private Selectable firstButtonAfterName; 

    public event Action<string> NameSubmitted;
    public string CurrentNameInput => nameInput != null ? nameInput.text : "";

    private void Awake()
    {   
        introGroup.gameObject.SetActive(true);
        pausePanel.SetActive(false);
        gameOverGroup.gameObject.SetActive(false);
        nameInput.characterLimit = HighScoreService.MaxNameLength;
        nameInput.onEndEdit.AddListener(text => NameSubmitted?.Invoke(text));
        nameInput.onSubmit.AddListener(_ =>
        EventSystem.current.SetSelectedGameObject(firstButtonAfterName.gameObject));
    }

    public IEnumerator PlayIntro(CharacterData character, int seconds)
    {
        introTitleText.text = character.characterName.ToUpper() + " · " + character.characterClass.ToUpper();

        if (controlsPanel != null)
        {
            countdownText.gameObject.SetActive(false);
            introTitleText.gameObject.SetActive(false);
            controlsPanel.SetActive(true);

            float t = 0f;
            while (t < controlsSeconds)
            {
                t += Time.unscaledDeltaTime;
                if (t >= controlsMinSeconds && AnyInputPressed()) break;
                yield return null;
            }

            controlsPanel.SetActive(false);
            countdownText.gameObject.SetActive(true);
            introTitleText.gameObject.SetActive(true);
        }

        for (int i = seconds; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return Pulse(countdownText.rectTransform, 0.9f);
        }

        countdownText.text = "¡A LUCHAR!";
        yield return Pulse(countdownText.rectTransform, 0.6f);
        yield return Fade(introGroup, 1f, 0f, 0.3f);
        introGroup.gameObject.SetActive(false);
    }

    private static bool AnyInputPressed() =>
    (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
    (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

    public void ShowPause(bool show) => pausePanel.SetActive(show); //MenuController selecciona el primer botón

    public void ShowGameOver(GameResult r, int previousBest, bool isNewRecord, int rank, string lastName)
    {
        finalScoreText.text = "Puntaje:" + r.score.ToString("N0");
        bestScoreText.text = "MEJOR:" + Mathf.Max(previousBest, r.score).ToString("N0");
        newRecordLabel.SetActive(isNewRecord);
        statsText.text = "Tiempo " + FormatTime(r.timeSurvived) + "\n"
                       + "Bajas:" + r.kills + "\n"
                       + "Jefes derrotados:" + r.bossesDefeated + "\n"
                       + "Combo máximo: x" + r.maxCombo;

        gameOverGroup.gameObject.SetActive(true);
        StartCoroutine(GameOverFadeIn());
            
        bool inTop = rank >= 0;
        nameRoot.SetActive(inTop);
        if (inTop)
        {
            nameInput.text = lastName;
            rankText.text = "Puesto #" + (rank + 1);
        }

        gameOverGroup.gameObject.SetActive(true);
        StartCoroutine(GameOverFadeIn());
    }

    private IEnumerator GameOverFadeIn()        
    {
        gameOverGroup.interactable = false; //evita saltarse la pantalla machacando teclas
        yield return Fade(gameOverGroup, 0f, 1f, 0.5f);
        yield return new WaitForSecondsRealtime(0.4f);
        gameOverGroup.interactable = true;
        if (nameRoot.activeSelf)
        {
            nameInput.Select();
            nameInput.ActivateInputField();
        }
    }

    //todo usa tiempo sin escala para funcionar con Time.timeScale = 0
    private IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }

    private IEnumerator Pulse(RectTransform target, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            target.localScale = Vector3.one * Mathf.Lerp(1.6f, 1f, 1f - (1f - k) * (1f - k));
            yield return null;
        }
        target.localScale = Vector3.one;
    }

    private static string FormatTime(float seconds)
    {
        int total = Mathf.FloorToInt(seconds);
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }
}