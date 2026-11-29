using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Expmanager : MonoBehaviour
{
    [SerializeField] int Level;
    [SerializeField] int currentExp;
    [SerializeField] int Exptolevel = 13;
    [SerializeField] float ExpGrowthMulti = 1.5f;
    public Slider ExpBar;
    public TMP_Text currentLevelText;

    private void Start()
    {
        UpdateUI();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            GainExp(2);
        }
    }
    public void GainExp(int amount)
    {
        currentExp += amount;
        if(currentExp >= Exptolevel)
        {
            LevelUp();
        }
        UpdateUI();
    }
    private void LevelUp()
    {
        Level++;
        currentExp -= Exptolevel;
        Exptolevel = Mathf.RoundToInt(Exptolevel * ExpGrowthMulti);
    }

    public void UpdateUI()
    {
        ExpBar.maxValue = Exptolevel;
        ExpBar.value = currentExp;
        currentLevelText.text = "Level: " + Level;
    }
}
