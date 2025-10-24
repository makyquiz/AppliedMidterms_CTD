using UnityEngine;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public Button resumeButton; 
    public Button quitButton;

    public float lerpSpeed = 5f;
    private bool isPaused = false;

    void Start()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        if (resumeButton)
            resumeButton.onClick.AddListener(ResumeGame);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();

        float targetAlpha = isPaused ? 1f : 0f;
        float targetScale = isPaused ? 1f : 0.9f;

        canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, Time.unscaledDeltaTime * lerpSpeed);
        canvasGroup.transform.localScale = Vector3.Lerp(
            canvasGroup.transform.localScale,
            Vector3.one * targetScale,
            Time.unscaledDeltaTime * lerpSpeed
        );

        canvasGroup.interactable = isPaused;
        canvasGroup.blocksRaycasts = isPaused;

        TowerSelectionManager.inputLocked = isPaused;
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
    }
}
