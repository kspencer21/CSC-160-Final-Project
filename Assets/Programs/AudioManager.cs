using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSound;
    [SerializeField] AudioSource SFXSound;
    public AudioClip walking;
    public AudioClip climbing;
    public AudioClip background;
    public AudioClip click;
    public AudioClip checkPoint;
    public AudioClip Win;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void SFXPlay(AudioClip clip, float pitch = 1f)
    {
        SFXSound.pitch = pitch;
        SFXSound.PlayOneShot(clip);
    }
}
