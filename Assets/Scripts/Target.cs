using UnityEngine;
using UnityEngine.EventSystems; 

public class Target : MonoBehaviour, IPointerDownHandler
{
    [Header("Configuración del Objeto")]
    [SerializeField] private int pointValue; 
    [SerializeField] private bool isGood;   

    private Rigidbody targetRb;

    void Start()
    {
        targetRb = GetComponent<Rigidbody>();
        
       
        targetRb.AddForce(VectorAction(), ForceMode.Impulse);
        
        
        targetRb.AddTorque(Random.Range(-10, 10), Random.Range(-10, 10), Random.Range(-10, 10), ForceMode.Impulse);
    }

    Vector3 VectorAction()
    {
        return Vector3.up * Random.Range(12, 16); 
    }

      public void OnPointerDown(PointerEventData eventData)
    {
        if (GameManager.Instance.isGameActive)
        {
            if (isGood)
            {
                GameManager.Instance.UpdateMarcador(pointValue); 
            
            }
            else
            {
                GameManager.Instance.UpdateLives(-1); 
                
            }

            Destroy(gameObject); 
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);

        
        if (other.CompareTag("Limit") && isGood)
        {
            GameManager.Instance.UpdateLives(-1);
        }
    }
    
public void HandleClick()
{
    if (isGood)
    {
        GameManager.Instance.UpdateMarcador(pointValue);
    
    }
    else
    {
        GameManager.Instance.UpdateLives(-1);
        
    }

    Destroy(gameObject);
}
}