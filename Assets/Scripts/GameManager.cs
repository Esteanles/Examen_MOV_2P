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
    private Button reiniciarButton; // Referencia al botón guardada

    [Header("Configuración de Sonido")]
    public AudioSource miAudioSource; // Arrastra el AudioSource de la jerarquía
    public AudioClip sonidoClic;      // Sonido al ganar puntos
    public AudioClip sonidoFallo;     // Sonido al perder vida
    public AudioClip sonidoStart;     // Sonido al presionar START
    public AudioClip sonidoReinicio;  // Sonido al presionar REINICIAR

    [Header("Música de Fondo")]
    public AudioSource musicaFondo;   // Arrastra aquí el objeto que tiene la música

    private void Awake()
    {
        // Sistema Singleton corregido
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Método para el botón de la escena START
    public void LoadGameScene()
    {
        // Cargamos la escena
        SceneManager.LoadScene("Game");
    }

    // Inicializa las variables al empezar a jugar
    public void StartGame()
    {
        Debug.Log("=== StartGame() fue llamado ===");
        
        // Esto hará que el sonido de inicio suene en cuanto cargue la escena 'Game'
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
            
            // Reproduce sonido de punto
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
        // El error NullReference ocurría porque la lista no estaba asignada en el Inspector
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

        // 1. DETENER LA MÚSICA DE FONDO
        if (musicaFondo != null)
        {
            musicaFondo.Stop();
            Debug.Log("✓ Música de fondo detenida");
        }

        // 2. DESACTIVAR TODOS LOS CORAZONES FORZADAMENTE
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

        // 3. REPRODUCIR SONIDO DE FALLO
        ReproducirSonido(sonidoFallo);

        // 4. ACTUALIZAR EL MARCADOR FINAL
        if (finalScoreText != null)
        {
            finalScoreText.text = "Puntaje: " + score;
            Debug.Log("✓ Marcador final actualizado: " + score);
        }
        else
        {
            Debug.LogError("✗ finalScoreText es NULL");
        }

        // 5. MOSTRAR EL PANEL DE GAME OVER
        if (gameOverPanel != null)
        {
            Debug.Log("Panel encontrado: " + gameOverPanel.name);
            Debug.Log("Panel activo antes: " + gameOverPanel.activeInHierarchy);
            
            // Activar el panel y su padre si es necesario
            gameOverPanel.SetActive(true);
            Debug.Log("Panel activo después: " + gameOverPanel.activeInHierarchy);
            
            // Verificar si el panel está dentro de un Canvas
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
            
            // 6. BUSCAR Y CONFIGURAR EL BOTÓN DE REINICIO AUTOMÁTICAMENTE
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
            // Buscar todos los botones dentro del panel
            Button[] botones = gameOverPanel.GetComponentsInChildren<Button>();
            
            if (botones.Length > 0)
            {
                reiniciarButton = botones[0]; // Asume que el primer botón es el de reinicio
                Debug.Log("Botón encontrado: " + reiniciarButton.name);
            }
            else
            {
                Debug.LogError("✗ No se encontró ningún botón en el Panel");
                return;
            }
        }
        
        // Limpiar listeners previos para evitar duplicados
        reiniciarButton.onClick.RemoveAllListeners();
        
        // Asignar el método RestartGame al evento OnClick del botón
        reiniciarButton.onClick.AddListener(RestartGame);
        Debug.Log("✓ Botón de reinicio configurado correctamente");
    }

    // Método para el botón de REINICIAR (regresa a la escena inicial)
    public void RestartGame()
    {
        Debug.Log("=== RestartGame() fue llamado ===");
        
        // Reproducir sonido de reinicio
        ReproducirSonido(sonidoReinicio);
        
        // Cargar la escena Start después de un pequeño delay para que se escuche el sonido
        Invoke("CargarEscenaStart", 0.3f);
    }
    
    private void CargarEscenaStart()
    {
        Debug.Log("Cargando escena: Start");
        SceneManager.LoadScene("Start");
    }

    // Función universal para reproducir efectos de sonido (SFX)
    public void ReproducirSonido(AudioClip clip)
    {
        // Si el AudioSource no está asignado, búscalo automáticamente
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