using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class DisplayPosition : MonoBehaviour
{
    [SerializeField] private List<GameObject> _position;
    private int _currentCount = 0;

    public void DisplayThis(GameObject theObject)
    {
        theObject.SetActive(true);
        theObject.transform.position = _position[_currentCount].transform.position;
        _currentCount++;
        
    }
}
