using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleporter : MonoBehaviour
{
    [Tooltip("Gidilecek sahnenin tam adı (Örn: CastleScene)")]
    public string sceneToLoad;
    
    [Tooltip("Diğer sahnede karakterin belireceği SpawnPoint'in ID'si")]
    public string destinationSpawnId;

    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TeleportManager.targetSpawnId = destinationSpawnId;
            
            // Sahnede SceneFader scriptine sahip siyah ekranı bul
            SceneFader fader = FindFirstObjectByType<SceneFader>();
            
            if (fader != null)
            {
                // Eğer fader bulunduysa, kararma animasyonunu başlat
                fader.StartCoroutine(fader.FadeOutAndLoad(sceneToLoad));
            }
            else
            {
                // Fader koymayı unuttuysan oyun çökmesin, eski usul direkt geçsin
                SceneManager.LoadScene(sceneToLoad);
            }
        }
    }*/

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TeleportManager.targetSpawnId = destinationSpawnId;
            
            // --- YENİ EKLENEN KRİTİK SATIRLAR ---
            // Sahneden ayrılmadan hemen önce oyuncunun bu sahnedeki SON konumunu kaydetmesini söylüyoruz
            SaveController saveCont = FindFirstObjectByType<SaveController>();
            if (saveCont != null)
            {
                saveCont.SaveGame(); 
            }
            // ------------------------------------
            
            // Sahnede SceneFader scriptine sahip siyah ekranı bul
            SceneFader fader = FindFirstObjectByType<SceneFader>();
            
            if (fader != null)
            {
                fader.StartCoroutine(fader.FadeOutAndLoad(sceneToLoad));
            }
            else
            {
                SceneManager.LoadScene(sceneToLoad);
            }
        }
    }
}