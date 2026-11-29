using UnityEngine;

public class PausingScript : MonoBehaviour
{
    public GameObject _pausingMenu;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            _pausingMenu.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
