using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Configuración UI")]
    public Image[] listaCorazones;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;

    [Header("Estado del Juego")]
    public int score = 0;
    public int vidas = 3;
    public bool isGameActive = false;

    [Header("Paneles UI")]
    public GameObject gameOverPanel;
    private Button reiniciarButton; 

    [Header("Configuración de Sonido")]
    public AudioSource miAudioSource; 
    public AudioClip sonidoClic;     
    public AudioClip sonidoFallo;     
    public AudioClip sonidoStart;    
    public AudioClip sonidoReinicio;  

    [Header("Música de Fondo")]
    public AudioSource musicaFondo;   

    private void Awake()
    {
    
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

 
    public void LoadGameScene()
    {

        SceneManager.LoadScene("Game");
    }

  
    public void StartGame()
    {
        Debug.Log("=== StartGame() fue llamado ===");
        
      
        ReproducirSonido(sonidoStart); 

        isGameActive = true;
        score = 0;
        vidas = 3;
        if(scoreText != null) scoreText.text = "Score: 0";
        ActualizarCorazonesUI();
        Debug.Log("Juego Iniciado");
    }

    public void UpdateMarcador(int puntos)
    {
        if (isGameActive)
        {
            score += puntos;
            if (scoreText != null) scoreText.text = "Score: " + score;
          
            ReproducirSonido(sonidoClic);
        }
    }

    public void UpdateLives(int livesToChange)
    {
        if (isGameActive)
        {
            vidas += livesToChange;
            ActualizarCorazonesUI();

            if (vidas <= 0)
            {
                GameOver();
            }
        }
    }

    void ActualizarCorazonesUI()
    {
        if (listaCorazones == null || listaCorazones.Length == 0) return;

        for (int i = 0; i < listaCorazones.Length; i++)
        {
            if (listaCorazones[i] != null)
            {
                listaCorazones[i].enabled = (i < vidas);
            }
        }
    }

    public void GameOver()
    {
        isGameActive = false;
        Debug.Log("=== GAME OVER INICIADO ===");

        
        if (musicaFondo != null)
        {
            musicaFondo.Stop();
            Debug.Log("✓ Música de fondo detenida");
        }

       
        if (listaCorazones != null && listaCorazones.Length > 0)
        {
            for (int i = 0; i < listaCorazones.Length; i++)
            {
                if (listaCorazones[i] != null)
                {
                    listaCorazones[i].enabled = false;
                    Debug.Log("✓ Corazón " + i + " desactivado");
                }
            }
        }

        
        ReproducirSonido(sonidoFallo);

       
        if (finalScoreText != null)
        {
            finalScoreText.text = "Puntaje: " + score;
            Debug.Log("✓ Marcador final actualizado: " + score);
        }
        else
        {
            Debug.LogError("✗ finalScoreText es NULL");
        }

        
        if (gameOverPanel != null)
        {
            Debug.Log("Panel encontrado: " + gameOverPanel.name);
            Debug.Log("Panel activo antes: " + gameOverPanel.activeInHierarchy);
            
    
            gameOverPanel.SetActive(true);
            Debug.Log("Panel activo después: " + gameOverPanel.activeInHierarchy);
           
            Canvas canvas = gameOverPanel.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                Debug.Log("Canvas encontrado: " + canvas.name);
                Debug.Log("Canvas activo: " + canvas.gameObject.activeInHierarchy);
            }
            else
            {
                Debug.LogWarning("⚠ El Panel no está dentro de un Canvas");
            }
            
            
            ConfigurarBotonReinicio();
            
            Debug.Log("✓ Panel de Game Over activado");
        }
        else
        {
            Debug.LogError("✗ gameOverPanel es NULL - no asignado en el Inspector");
        }
    }

    private void ConfigurarBotonReinicio()
    {
        if (reiniciarButton == null)
        {
           
            Button[] botones = gameOverPanel.GetComponentsInChildren<Button>();
            
            if (botones.Length > 0)
            {
                reiniciarButton = botones[0]; 
                Debug.Log("Botón encontrado: " + reiniciarButton.name);
            }
            else
            {
                Debug.LogError("✗ No se encontró ningún botón en el Panel");
                return;
            }
        }
        
     
        reiniciarButton.onClick.RemoveAllListeners();
        
       
        reiniciarButton.onClick.AddListener(RestartGame);
        Debug.Log("✓ Botón de reinicio configurado correctamente");
    }

   
    public void RestartGame()
    {
        Debug.Log("=== RestartGame() fue llamado ===");
        
        
        ReproducirSonido(sonidoReinicio);
        
       
        Invoke("CargarEscenaStart", 0.3f);
    }
    
    private void CargarEscenaStart()
    {
        Debug.Log("Cargando escena: Start");
        SceneManager.LoadScene("Start");
    }

    public void ReproducirSonido(AudioClip clip)
    {
       
        if (miAudioSource == null)
        {
            miAudioSource = GetComponent<AudioSource>();
            Debug.LogWarning("AudioSource no estaba asignado. Se buscó automáticamente.");
        }

        if (clip != null && miAudioSource != null)
        {
            miAudioSource.PlayOneShot(clip);
            Debug.Log("Reproduciendo sonido: " + clip.name);
        }
        else
        {
            if (clip == null) Debug.LogError("AudioClip es NULL - no asignado en el Inspector");
            if (miAudioSource == null) Debug.LogError("AudioSource es NULL - verifica el Inspector");
        }
    }
}