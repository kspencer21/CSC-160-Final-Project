using UnityEngine;
using UnityEngine.Rendering;

public class ControlMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject container;
    AudioManager audioManager;
    void Awake()
    {
        audioManager=GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    // Update is called once per frame
    public void onControlButtonClick()
    {
        audioManager.SFXPlay(audioManager.click);
        if (!container.activeSelf)
        {
            container.SetActive(true);

        }
        else
        {
            container.SetActive(false);
        }
        
        
    }


}
