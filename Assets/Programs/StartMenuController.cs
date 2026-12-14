using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    AudioManager audioManager;
    void Awake()
    {
        audioManager=GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    public void OnStartClick()
    {
        audioManager.SFXPlay(audioManager.click);
        SceneManager.LoadScene("firstLevelTest");
        

    }


    public void OnExitClick()
    {
        audioManager.SFXPlay(audioManager.click);
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
        #endif
        Application.Quit();
    }
}
