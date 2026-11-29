using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{
    public GameObject _pausingMenu;
    [SerializeField] private GameObject _gameObjectiveScene;
    private void Start()
    {
        _gameObjectiveScene.SetActive(true);
        Time.timeScale = 0;
    }
    public void StartGame()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1;
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void Restart()
    {
        SceneManager.LoadScene(1);
    }
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }
    public void Resume()
    {
        _pausingMenu.SetActive(false);
        Time.timeScale = 1;
    }
}
