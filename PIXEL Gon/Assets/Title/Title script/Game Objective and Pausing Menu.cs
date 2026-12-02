using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectiveandPausingMenu : MonoBehaviour
{
    
    [SerializeField] List<GameObject> _canva = new List<GameObject>();
    private int _canvaCount = 0;
    private void Start()
    {
        _canva[_canvaCount].SetActive(true);
       
        Time.timeScale = 0;
    }
    
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && _canvaCount + 1 == _canva.Count)
        {
            gameObject.SetActive(false);
            
            Time.timeScale = 1;
        }
        if (Input.GetKeyDown(KeyCode.Space) && _canvaCount == 0)
        {
            _canva[_canvaCount].SetActive(false);
            _canvaCount++;
            _canva[_canvaCount].SetActive(true);
            Time.timeScale = 0;
        }

    }
   
}
