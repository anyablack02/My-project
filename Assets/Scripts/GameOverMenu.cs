using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
  
    private delegate void MenuAction();

    [SerializeField] private GameObject panel;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    void OnEnable()
    {
        GameEvents.OnPlayerDied += Show;  
    }

    void OnDisable()
    {
        GameEvents.OnPlayerDied -= Show; 
    }

    void Start()
    {
        panel.SetActive(false);
    }

    private void Show()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;   
    }

    public void Restart()
    {
        
        MenuAction action = LoadCurrentScene;
        ResumeTimeAnd(action);
    }

    public void ToMainMenu()
    {
        
        MenuAction action = delegate ()
        {
            SceneManager.LoadScene(mainMenuSceneName);
        };
        ResumeTimeAnd(action);
    }

    public void Quit()
    {
     
        ResumeTimeAnd(delegate
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        });
    }

   
    private void ResumeTimeAnd(MenuAction action)
    {
        Time.timeScale = 1f;
        action();
    }

    private void LoadCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}