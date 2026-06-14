using UnityEngine;
using UnityEngine.SceneManagement; // Sahneler arası geçiş için gerekli
using System.IO;                   // Dosya silme (File.Delete) işlemleri için gerekli

public class MainMenuManager : MonoBehaviour
{
    [Header("Sahne Ayarları")]
    [Tooltip("Ana oyun sahnenizin tam adını buraya yazın")]
    public string gameSceneName = "GameScene"; // Kendi oyun sahnene göre burayı değiştir

    // NEW GAME BUTONU İÇİN
    public void StartNewGame()
    {
        // Kayıt dosyası umrumuzda değil, direkt olarak oyunu başlatır.
        // Eğer oyun içinde de kayıt yoksa baştan başlatma mantığı varsa, bu yeterlidir.
        SceneManager.LoadScene(gameSceneName);
    }

    // RESTART BUTONU İÇİN
    public void RestartGame()
    {
        // saveData.json dosyasının işletim sistemindeki (Mac/Win) tam yolunu buluyoruz
        string saveFilePath = Path.Combine(Application.persistentDataPath, "saveData.json");

        // Eğer bu isimde bir dosya gerçekten varsa...
        if (File.Exists(saveFilePath))
        {
            // Dosyayı sil
            File.Delete(saveFilePath);
            Debug.Log("Mevcut kayıt dosyası başarıyla silindi: " + saveFilePath);
        }
        else
        {
            Debug.Log("Silinecek bir kayıt dosyası zaten yok. Temiz başlanıyor.");
        }

        // Dosya silindikten (veya zaten hiç olmadığından emin olunduktan) sonra oyunu yükle
        SceneManager.LoadScene(gameSceneName);
    }

    // --- DİĞER TUŞLAR (Sonradan içini doldurabilirsin) ---

    public void OpenOptions()
    {
        Debug.Log("Ayarlar menüsü açılacak...");
        // İleride buraya Options panelini aktif eden bir kod yazabilirsin.
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan çıkılıyor...");
        Application.Quit(); // Not: Unity Editor içinde Quit çalışmaz, sadece Build alınca çalışır.
    }
}