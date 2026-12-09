using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    [Header("── Buttons ──────────────────────")]
    public Button mainMenuButton;
    public Button nextSceneButton; // optional

    void Start()
    {
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);

        if (nextSceneButton != null)
            nextSceneButton.onClick.AddListener(GoToNextScene);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Scene_MainMenu");
    }

    public void GoToNextScene()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
    }
}