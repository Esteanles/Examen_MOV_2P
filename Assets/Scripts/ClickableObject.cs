using UnityEngine;
using UnityEngine.EventSystems;
public class ClickableObject : MonoBehaviour, IPointerDownHandler
{
    private Target targetScript;

    void Awake()
    {
     
        targetScript = GetComponent<Target>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Solo enviamos el click si el juego está activo
        if (GameManager.Instance != null && GameManager.Instance.isGameActive)
        {
        
            targetScript.HandleClick(); 
        }
    }

   

}