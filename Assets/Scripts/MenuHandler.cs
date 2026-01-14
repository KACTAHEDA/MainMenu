using UnityEngine;

public class MenuHandler : MonoBehaviour
{
    [SerializeField] private RectTransform _mainMenuPanel;
    [SerializeField] private RectTransform _playPanel;
    [SerializeField] private RectTransform _authorsPanel;
    [SerializeField] private RectTransform _exitPanel;

    private void Awake()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        _mainMenuPanel.gameObject.SetActive(true);
        _playPanel.gameObject.SetActive(false);
        _authorsPanel.gameObject.SetActive(false);
        _exitPanel.gameObject.SetActive(false);
    }

    public void PlayGame()
    {
        _mainMenuPanel.gameObject.SetActive(false);
        _playPanel.gameObject.SetActive(true);
    }

    public void ShowAuthors()
    {
        _mainMenuPanel.gameObject.SetActive(false);
        _authorsPanel.gameObject.SetActive(true);
    }

    public void ShowExitMenu()
    {
        _mainMenuPanel.gameObject.SetActive(false);
        _exitPanel.gameObject.SetActive(true);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}
