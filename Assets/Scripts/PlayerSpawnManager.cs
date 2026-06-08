using UnityEngine;
using UnityEngine.SceneManagement;
using Cinemachine;

public class PlayerSpawnManager : MonoBehaviour
{
    private static PlayerSpawnManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            
            if (transform.parent != null)
            {
                transform.SetParent(null);
            }
            
            // BURASI ÇOK ÖNEMLİ: Önünde // işareti OLMAMALI!
            DontDestroyOnLoad(gameObject); 
        }
        else if (instance != this)
        {
            gameObject.SetActive(false);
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
        if (instance != this) return;

        // 1. Işınlanma Noktasını Bul ve Karakteri Taşı
        if (!string.IsNullOrEmpty(TeleportManager.targetSpawnId))
        {
            SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
            
            foreach (SpawnPoint sp in spawnPoints)
            {
                if (sp.spawnId == TeleportManager.targetSpawnId)
                {
                    transform.position = sp.transform.position;
                    TeleportManager.targetSpawnId = ""; 
                    break;
                }
            }
        }

        // 2. Kameranın Bizi Yeniden Takip Etmesini Sağla
        GameObject camObj = GameObject.FindWithTag("MainCamera"); 
        
        if (camObj != null)
        {
            var cinemachineBrain = camObj.GetComponent<CinemachineBrain>();
            if(cinemachineBrain != null)
            {
                // Cinemachine 2.x versiyonu için sahnede Virtual Camera'yı buluyoruz
                var vCam = Object.FindFirstObjectByType<CinemachineVirtualCamera>();
                if(vCam != null)
                {
                    vCam.Follow = transform;
                    // Eğer top-down oyununda kameranın dönüşü de karaktere kilitliyse alttakini de açabilirsin:
                    // vCam.LookAt = transform; 
                }
            }
        }
    }
}
