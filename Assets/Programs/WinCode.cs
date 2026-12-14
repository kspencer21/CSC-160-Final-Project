using UnityEngine;
using UnityEngine.SceneManagement;

public class WinCode : MonoBehaviour
{
    public GameObject container;



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Win")
        {
            if (!container.activeSelf)
            {
                container.SetActive(true);
            }
        }
    }

    public void OnExitClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
        #endif
        Application.Quit();
    }

    public void OnMainMenuClick()
    {
        if (container.activeSelf)
        {
            container.SetActive(false);
        }
        SceneManager.LoadScene("StartScreen");


    }


}
