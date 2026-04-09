using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableObject : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Object2D objectData;
    private ExampleApp exampleApp;

    public void Init(Object2D data, ExampleApp app)
    {
        objectData = data;
        exampleApp = app;

        Debug.Log("DraggableObject Init uitgevoerd voor object: " + data.Id);
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (rectTransform == null)
        {
            Debug.LogError("rectTransform is null");
            return;
        }

        if (objectData == null)
        {
            Debug.LogError("objectData is null - Init() was waarschijnlijk niet aangeroepen.");
            return;
        }

        if (exampleApp == null)
        {
            Debug.LogError("exampleApp is null - Init() was waarschijnlijk niet aangeroepen.");
            return;
        }

        objectData.PositionX = rectTransform.anchoredPosition.x;
        objectData.PositionY = rectTransform.anchoredPosition.y;

        Debug.Log("Nieuwe positie opgeslagen: " + objectData.PositionX + ", " + objectData.PositionY);

        exampleApp.UpdateObjectPosition(objectData);
    }
}