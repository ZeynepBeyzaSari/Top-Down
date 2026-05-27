using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Coroutine (Zamana yayılmış işlemler) için gerekli

public class SceneFader : MonoBehaviour
{
    [Tooltip("Şeffaflığı kontrol edeceğimiz bileşen")]
    public CanvasGroup fadeGroup;
    
    [Tooltip("Ekranın kararma ve aydınlanma süresi (saniye)")]
    public float fadeDuration = 0.5f;

    private void Start()
    {
        // Sahne ilk açıldığında ekran siyahtır, yavaşça aydınlat (Fade In)
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        fadeGroup.alpha = 1f; // Tamamen siyah başlat
        
        while (fadeGroup.alpha > 0)
        {
            // Zamanla şeffaflaştır
            fadeGroup.alpha -= Time.deltaTime / fadeDuration;
            yield return null; // Bir sonraki kareyi (frame) bekle
        }
    }

    // Teleporter scripti geçiş yapılacağı zaman bu fonksiyonu tetikleyecek
    public IEnumerator FadeOutAndLoad(string sceneName)
    {
        fadeGroup.alpha = 0f;
        
        while (fadeGroup.alpha < 1)
        {
            // Zamanla siyahlaştır
            fadeGroup.alpha += Time.deltaTime / fadeDuration;
            yield return null;
        }
        
        // Ekran tamamen siyah olduğunda yeni sahneyi yükle
        SceneManager.LoadScene(sceneName);
    }
}