using UnityEngine;
using UnityEngine.SceneManagement;


public class BGMmanager : MonoBehaviour
{
    private static BGMmanager _bgmManager;
    [SerializeField] private AudioSource _bgMusic;
    [SerializeField] private AudioSource _loseSFX;

    private void Awake()
    {
        if(_bgmManager != null)
        {
            Destroy(gameObject);
            return;
        }
        _bgmManager = this;
        DontDestroyOnLoad(gameObject);

        _bgMusic = GetComponent<AudioSource>();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void Start()
    {
        CheckMusic(SceneManager.GetActiveScene().buildIndex);
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CheckMusic(scene.buildIndex);
    }
   
    private void CheckMusic(int sceneIndex)
    {
        if(sceneIndex >= 0 && sceneIndex <= 2)
        {
            if (!_bgMusic.isPlaying)
            {
                _bgMusic.Play();
            }
        }
        else
        {
            _bgMusic.Stop();
            _loseSFX.Play();
        }
    }
}
