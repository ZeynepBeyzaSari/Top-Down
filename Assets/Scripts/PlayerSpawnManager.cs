using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawnManager : MonoBehaviour
{
    private static PlayerSpawnManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            // Eğer karakterin sahneler arası gitmesini istiyorsan burayı açabilirsin:
            DontDestroyOnLoad(gameObject); 
        }
        else if (instance != this)
        {
            // EĞER SAHNEDE ZATEN BİR OYUNCU VARSA VE BU YENİ DOĞAN BİR KOPYAYSA, KENDİNİ YOK ET!
            Destroy(gameObject);
            return;
        }
    }

    private void OnEnable()
    {
        // Sahne yüklendiğinde çalışacak olayı dinlemeye başla
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // Dinlemeyi bırak
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Kendini yok eden kopya objelerin bu kodu çalıştırmasını engelle
        if (instance != this) return;

        if (!string.IsNullOrEmpty(TeleportManager.targetSpawnId))
        {
            SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
            
            foreach (SpawnPoint sp in spawnPoints)
            {
                if (sp.spawnId == TeleportManager.targetSpawnId)
                {
                    transform.position = sp.transform.position;
                    TeleportManager.targetSpawnId = ""; // Hafızayı temizle
                    break;
                }
            }
        }
    }
}
