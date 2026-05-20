using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleporter : MonoBehaviour
{
    [Tooltip("Gidilecek sahnenin tam adı (Örn: CastleScene)")]
    public string sceneToLoad;
    
    [Tooltip("Diğer sahnede karakterin belireceği SpawnPoint'in ID'si")]
    public string destinationSpawnId;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Eğer trigger'a giren obje Player ise
        if (collision.CompareTag("Player"))
        {
            // Hafızaya hedef noktayı yaz
            TeleportManager.targetSpawnId = destinationSpawnId;
            
            // Yeni sahneyi yükle
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}