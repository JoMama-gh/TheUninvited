using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
public class DocumentDragger : MonoBehaviour, IDragHandler
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnDrag(PointerEventData eventData)
    {
        // Haetaan hiiren/sormen sijainti uudella Input Systemillä
        if (Pointer.current != null)
        {
            Vector2 mousePos = Pointer.current.position.ReadValue();
            transform.position = mousePos;
        }
    }
}
