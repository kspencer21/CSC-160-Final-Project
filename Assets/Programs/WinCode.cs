using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class WinCode : MonoBehaviour
{
    public GameObject container;
    AudioManager audioManager;
    void Awake()
    {
        audioManager=GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Win")
        {
            if (!container.activeSelf)
            {
                container.SetActive(true);
                float clickPitch = Random.Range(1.5f, 1.7f);
                audioManager.SFXPlay(audioManager.Win, clickPitch);
            }
        }
    }

    public void OnExitClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
        #endif
        Application.Quit();
        audioManager.SFXPlay(audioManager.click);
    }

    public void OnMainMenuClick()
    {
        if (container.activeSelf)
        {
            container.SetActive(false);
        }
        SceneManager.LoadScene("StartScreen");
        audioManager.SFXPlay(audioManager.click);


    }


}
