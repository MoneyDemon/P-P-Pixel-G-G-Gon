using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Cooldown : MonoBehaviour
{
    [SerializeField] private Slider _cdSlider;
    [SerializeField] private TMP_Text _cdText;
    [SerializeField] private Image _icon;
    [SerializeField] private Image _fill;
    [SerializeField] private bool _minusByTime = false;
    public float LastFor = 15f;
    public float MaxLast = 15f;
    public float CD = 0f;
    public float MaxCD = 15f;
    public int CDCheck = 0;
    private void Update()
    {
        if(CDCheck == 1)
        {
            _icon.color = Color.grey;
            _fill.color = Color.red;
            if(CD < MaxCD)
            {
                CD += Time.deltaTime;
            }
            else
            {
                LastFor = MaxLast;
                CDCheck = 0;
            }
            _cdSlider.value = CD / MaxCD;
            _cdText.text = Mathf.CeilToInt(CD).ToString();
        }
        else if (CDCheck == 0)
        {
            _icon.color = Color.white;
            _fill.color= Color.white;
            if (LastFor > 0f)
            {
                if (_minusByTime == true)
                {
                    LastFor -= Time.deltaTime;
                }
            }
            else
            {
                CD = 0f;
                CDCheck = 1;
            }
            _cdSlider.value = LastFor / MaxLast;
            _cdText.text = Mathf.CeilToInt(LastFor).ToString();
        }
    }
}
