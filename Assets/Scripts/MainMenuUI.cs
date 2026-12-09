using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("── Buttons ──────────────────────")]
    public Button startButton;
    public Button quitButton;

    [Header("── Version Label ─────────────────")]
    public TextMeshProUGUI versionText;

    // ──────────────────────────────────────────────────────
    void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartExperience);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitApplication);

        if (versionText != null)
            versionText.text =
                "Unity 6.4.5f1  |  XR Interaction Toolkit 3.x\n" +
                "Diploma in Electrical Engineering  |  2025";
    }

    void StartExperience()
    {
        Debug.Log("[MainMenu] Loading Installation Scene...");
        SceneManager.LoadScene("Scene_Installation");
    }

    void QuitApplication()
    {
        Debug.Log("[MainMenu] Quitting...");
        Application.Quit();

        // In editor, stop play mode instead
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}