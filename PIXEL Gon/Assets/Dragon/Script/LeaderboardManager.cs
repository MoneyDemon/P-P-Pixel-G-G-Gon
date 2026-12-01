using TMPro;
using UnityEngine;

public class LeaderboardManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _leaderboardText;
    private SaveManager _saveManager;


    private void Start()
    {
        if (_saveManager == null)
        {
            _saveManager = FindFirstObjectByType<SaveManager>();
        }

        SaveData saveData = _saveManager.LoadGame();

        if (saveData != null)
        {
            _leaderboardText.text =
                $"Best Player: {saveData._playerName}\nHighest Wave: {saveData._highestWave}";
        }
        else
        {
            _leaderboardText.text = "No High Score";
        }
    }



}