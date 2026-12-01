using UnityEngine;

public class GameObjectiveandPausingMenu : MonoBehaviour
{
    [SerializeField] private GameObject _pausingMenu;
    [SerializeField] private GameObject _gameObjectiveScene;
    private void Start()
    {
        _gameObjectiveScene.SetActive(true);
        Time.timeScale = 0;
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            _pausingMenu.SetActive(true);
            Time.timeScale = 0;
        }
    }
    public void Resume()
    {
        _pausingMenu.SetActive(false);
        Time.timeScale = 1;
    }
}
