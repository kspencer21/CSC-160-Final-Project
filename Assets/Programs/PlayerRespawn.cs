using UnityEngine;
using UnityEngine.UIElements;
using System;
using Unity.VisualScripting;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;



public class PlayerRespawn : MonoBehaviour
{

    AudioManager audioManager;
    void Awake()
    {
        audioManager=GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    private Transform currentCheckPoint;
    private Vector3 startPosition;
    public GameObject container;

    public void Start()
    {
        startPosition=transform.position;
    }

    public void Respawn()
    {
        if (currentCheckPoint !=null)
        {
            transform.position = currentCheckPoint.position;
        }
        else
        {
            transform.position=startPosition;
        }
        audioManager.SFXPlay(audioManager.click);


    }

    public void RestartFromStart()
    {
       transform.position = startPosition;
            
        if (container.activeSelf)
        {
            container.SetActive(false);
        }

        audioManager.SFXPlay(audioManager.click);

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Respawn")
        {
            currentCheckPoint=collision.transform;
            collision.enabled=false;
            float clickPitch = Random.Range(1.5f, 1.7f);
            audioManager.SFXPlay(audioManager.checkPoint, clickPitch);
        }
    }


}
