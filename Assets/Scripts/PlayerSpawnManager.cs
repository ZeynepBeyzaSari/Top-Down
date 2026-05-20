using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawnManager : MonoBehaviour
{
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
        // Eğer gidilecek belirli bir nokta varsa
        if (!string.IsNullOrEmpty(TeleportManager.targetSpawnId))
        {
            // Sahnedeki tüm SpawnPoint objelerini bul
            SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
            
            foreach (SpawnPoint sp in spawnPoints)
            {
                // Sahnedeki SpawnPoint ID'si, hafızadaki hedef ID ile eşleşiyorsa
                if (sp.spawnId == TeleportManager.targetSpawnId)
                {
                    // Karakterin pozisyonunu o noktanın pozisyonuna eşitle
                    transform.position = sp.transform.position;
                    
                    // İşimiz bittiği için hafızayı temizle (opsiyonel ama güvenli)
                    TeleportManager.targetSpawnId = ""; 
                    break;
                }
            }
        }
    }
}
