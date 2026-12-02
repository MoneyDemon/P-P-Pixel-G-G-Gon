using System.Collections;
using System.Collections.Generic;
using System.Net;

using Unity.VisualScripting;
using UnityEngine;

public class Upgrade : MonoBehaviour
{
    #region get Game object ref
    [SerializeField] private List<GameObject> _turret;
    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _tower;
    [SerializeField] private GameObject _ui;
    [SerializeField] private GameObject _turretSpawner;
    [SerializeField] private BulletSpawner _bulletSpawner;
    [SerializeField] private EclecticFieldManagerScript _eclecticFieldManager;
    [SerializeField] private WallManager _wallManager;
    [SerializeField] private GameObject _bulletUpgrade;
    [SerializeField] private GameObject _wallUpgrade;
    [SerializeField] private GameObject _eclecticFieldUpgrade;
    [SerializeField] private GameObject _turretUpgrade;
    [SerializeField] private Cooldown _cdDisplayEclecticField;
    [SerializeField] private Cooldown _cdDisplayTurret;
    [SerializeField] private DisplayPosition _disPo;
    public List<GameObject> AllUpgradePossible;
    #endregion
    #region create Value
    int _currentTurretUpgrade = 0;
    int _maxUpgrade = 2;
    int _maxUpgradeForBullet = 3;
    int _eclecticFieldSetTrue = 0;
    int currentwallupgrade = 0;
    int currentbulletupgrade = 0;
    int currenteclecticfieldupgrade = 0;
    public int MaxUpgradeCount = 0;
    #endregion
    private void Awake()
    {
        AllUpgradePossible = new List<GameObject>
      {
        _bulletUpgrade,
        _wallUpgrade,
        _eclecticFieldUpgrade,
        _turretUpgrade
      };
    }
    #region Upgrade Wall Medthod
    public void UpgradeWall()
    {
        if (currentwallupgrade < _maxUpgrade)
        {
            currentwallupgrade++;
           _wallManager.CurrentWallUpgrade++;
           _wallManager.WallMaxPlace += 2;
        }
        if (currentwallupgrade == _maxUpgrade)
        {
            AllUpgradePossible.Remove(_wallUpgrade);
            _wallUpgrade.SetActive(false);
            MaxUpgradeCount++;
        }
        _ui.SetActive(false);
        Time.timeScale = 1;
    }
    #endregion
    #region Upgrade Bullets Medthod
    public void UpgradeBullet()
    {
        if(currentbulletupgrade < _maxUpgradeForBullet)
        {
            currentbulletupgrade++;
            _bulletSpawner._currentBulletUpgrade++;
            _bulletSpawner.speed += 0.3f;
            _bulletSpawner.firingRate -= 0.1f;
            _bulletSpawner.bulletLife -= 0.5f;
        }
        if(currentbulletupgrade == _maxUpgradeForBullet)
        {
            AllUpgradePossible.Remove(_bulletUpgrade);
            _bulletUpgrade.SetActive(false);
            MaxUpgradeCount++;
        }
        _ui.SetActive(false);
        Time.timeScale = 1;
    }
    #endregion
    #region Upgrade Electic Field Medthod
    public void UpgradeElecticField()
    {
        
        if(currenteclecticfieldupgrade <= _maxUpgrade && _eclecticFieldSetTrue >= 1)
        {
            if (currenteclecticfieldupgrade < _maxUpgrade)
            {
                currenteclecticfieldupgrade++;
                _eclecticFieldManager._currentEleticFieldUpgrade++;
            }
            if (_eclecticFieldSetTrue > 1)
            {
                _eclecticFieldManager._previousIndex++;
            }
            _eclecticFieldSetTrue++;
            _eclecticFieldManager._electicField[currenteclecticfieldupgrade].SetActive(true);
            
            
        }
        else if (currenteclecticfieldupgrade == 0 && _eclecticFieldSetTrue == 0)
        {
            _eclecticFieldManager._electicField[0].SetActive(true);
            _disPo.DisplayThis(_cdDisplayEclecticField.gameObject);
            _eclecticFieldSetTrue++;
        }
        if (currenteclecticfieldupgrade == _maxUpgrade)
        {
            AllUpgradePossible.Remove(_eclecticFieldUpgrade);
            _eclecticFieldUpgrade.SetActive(false);
            MaxUpgradeCount++;
        }
        _ui.SetActive(false);
        Time.timeScale = 1;
    }
    #endregion
    #region Upgrade Turret Medthod
    public void UpgradeTurret()
    {

        if (_currentTurretUpgrade < 6)
        {
            if (GameObject.FindWithTag("Turret") != null)
            {
                GameObject[] _existingTurret = GameObject.FindGameObjectsWithTag("Turret");
                foreach(GameObject _turret in _existingTurret)
                {
                    Destroy(_turret);
                }
            }
            Instantiate(_turret[_currentTurretUpgrade], _turretSpawner.transform.position, Quaternion.identity);
            _cdDisplayTurret.LastFor = 10f;
            _cdDisplayTurret.CDCheck = 0;
            if( _currentTurretUpgrade == 0)
            {
                _disPo.DisplayThis(_cdDisplayTurret.gameObject);
            }
            _currentTurretUpgrade++;
        }
        if (_currentTurretUpgrade == 6)
        {
            AllUpgradePossible.Remove(_turretUpgrade);
            _turretUpgrade.SetActive(false);
            MaxUpgradeCount++;
        }
        _ui.SetActive(false);
        Time.timeScale = 1;
    }

    #endregion
}
