using UnityEngine;

public class GameStarter : MonoBehaviour
{
    private void Start()
    {
        // Llama a StartGame del GameManager cuando la escena carga
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
            Debug.Log("GameStarter: StartGame() fue llamado");
        }
        else
        {
            Debug.LogError("GameManager.Instance es NULL");
        }
    }
}
