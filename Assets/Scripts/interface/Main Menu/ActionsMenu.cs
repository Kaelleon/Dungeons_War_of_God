using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ActionsMenu : MonoBehaviour
{
    [Header("Récords")]
    [SerializeField] private GameObject recordsPanel;
    [SerializeField] private RecordsPanel recordsView;
    [SerializeField] private Button recordsCloseButton;
    [SerializeField] private Button recordsMenuButton;   // el botón "Récords" del menú
    [SerializeField] private GameObject menuButtonsRoot; // contenedor de los botones del menú

    private void Start()
    {
        if (recordsPanel != null) recordsPanel.SetActive(false);
    }

    private void Update()
    {
        if (recordsPanel != null && recordsPanel.activeSelf &&
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseRecords();
    }

    public void Jugar() => SceneManager.LoadScene("CharacterSelect");

    public void Records()
    {
        recordsView.Refresh();
        menuButtonsRoot.SetActive(false);
        recordsPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(recordsCloseButton.gameObject);
    }

    public void CloseRecords() // conéctalo al botón "Volver" del panel
    {
        recordsPanel.SetActive(false);
        menuButtonsRoot.SetActive(true);
        EventSystem.current.SetSelectedGameObject(recordsMenuButton.gameObject);
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}