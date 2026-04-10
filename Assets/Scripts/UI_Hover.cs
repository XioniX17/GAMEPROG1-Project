using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UI_Hover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    //scale
    public float ScaleRate = 1.5f;

    private bool isHovered = false; //To check if the Mouse if Hovering over the button
    private Vector3 ogScale; //Stores the original size of the object before scaling up
    [SerializeField] GameObject SelectionHover;

    void Start()
    { 
        ogScale = SelectionHover.transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;

        //scale up
        SelectionHover.transform.localScale = ogScale * ScaleRate;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;

        //scale back
        SelectionHover.transform.localScale = ogScale;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
