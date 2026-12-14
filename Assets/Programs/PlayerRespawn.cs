using UnityEngine;
using UnityEngine.UIElements;
using System;
using Unity.VisualScripting;
using UnityEngine.Rendering;

public class PlayerRespawn : MonoBehaviour
{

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


    }

    public void RestartFromStart()
    {
       transform.position = startPosition;
            
        if (container.activeSelf)
        {
            container.SetActive(false);
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Respawn")
        {
            currentCheckPoint=collision.transform;
            collision.enabled=false;
        }
    }
}
