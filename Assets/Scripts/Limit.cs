using UnityEngine;

public class Limit : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
       
        Destroy(other.gameObject);
        
        
    }
}
