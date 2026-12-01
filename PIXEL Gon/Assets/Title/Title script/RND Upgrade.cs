using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RNDUpgrade : MonoBehaviour
{
    [SerializeField] private List<GameObject> _appearPosition;
    [SerializeField] private Upgrade _upgradeScript;
    

    private void OnEnable()
    {
        if(_appearPosition.Count == 3 && _upgradeScript.MaxUpgradeCount == 2)
        {
            _appearPosition.RemoveAt(0);
            _upgradeScript.MaxUpgradeCount = 0;
        }
        else if(_appearPosition.Count == 2 && _upgradeScript.MaxUpgradeCount == 1)
        {
            _appearPosition.RemoveAt(0);
            _upgradeScript.MaxUpgradeCount = 0;
        }
        if( _upgradeScript.AllUpgradePossible.Count > 0)
        {
            for (int i = 0; i < _upgradeScript.AllUpgradePossible.Count; i++)
            {
                _upgradeScript.AllUpgradePossible[i].SetActive(false);
            }
            RandomPickUpgrade();
        }
    }
    private void RandomPickUpgrade()
    {
        List<int> _availableUpgrades = new List<int>();
        for (int i = 0; i < _upgradeScript.AllUpgradePossible.Count; i++)
        {
            _availableUpgrades.Add(i);
        }
        for(int i = 0; i < _appearPosition.Count; i++)
        {
            int _randomIndex = Random.Range(0, _availableUpgrades.Count);
            int _selectedUpgradeIndex = _availableUpgrades[_randomIndex]; 
            GameObject _selectedUpgrade = _upgradeScript.AllUpgradePossible[_selectedUpgradeIndex];
            _availableUpgrades.RemoveAt(_randomIndex);
            SetPositionForSelectedUpgrade(_selectedUpgrade, i);
        }
    }
    private void SetPositionForSelectedUpgrade(GameObject selectedUpgrade,int position)
    {
        selectedUpgrade.transform.position = _appearPosition[position].transform.position;
        selectedUpgrade.SetActive(true);
    }
}
