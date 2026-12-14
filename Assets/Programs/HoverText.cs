using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverText : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject HoverTextObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (HoverTextObject != null)
        {
            HoverTextObject.SetActive(false);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (HoverTextObject != null)
        {
            HoverTextObject.SetActive(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (HoverTextObject != null)
        {
            HoverTextObject.SetActive(false);
        }
    }
}
