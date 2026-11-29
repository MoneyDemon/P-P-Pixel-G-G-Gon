using UnityEngine;

public class GameObjectiveUI : MonoBehaviour
{
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            Time.timeScale = 1;
            this.gameObject.SetActive(false);
        }
    }
}
