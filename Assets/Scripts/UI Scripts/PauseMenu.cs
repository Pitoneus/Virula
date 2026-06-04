using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button quitButton;

    private bool isPaused = false;

    private void Start()
    {
        // Скрываем меню при старте
        pauseMenuPanel.SetActive(false);

        // Назначаем кнопки
        resumeButton.onClick.AddListener(ResumeGame);
        quitButton.onClick.AddListener(QuitGame);

        // Подписываемся на событие паузы из GameInput
        if (GameInput.Instance != null)
            GameInput.Instance.OnPausePerformed += TogglePause;
        else
            Debug.LogError("GameInput.Instance is not found!");
    }

    private void OnDestroy()
    {
        if (GameInput.Instance != null)
            GameInput.Instance.OnPausePerformed -= TogglePause;
    }

    private void TogglePause(object sender, System.EventArgs e)
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    private void PauseGame()
    {
        isPaused = true;
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;

        // Отключаем ввод игрока
        if (GameInput.Instance != null)
            GameInput.Instance.SwitchInput(false);
    }

    private void ResumeGame()
    {
        isPaused = false;
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;

        // Включаем ввод обратно
        if (GameInput.Instance != null)
            GameInput.Instance.SwitchInput(true);
    }

    private void QuitGame()
    {
        Application.Quit();
    }
}
