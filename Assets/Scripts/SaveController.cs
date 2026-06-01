using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController inventoryController;
    private Chest[] chests;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeComponents();
        LoadGame();
    }

    private void InitializeComponents()
    {
        Debug.Log("SAVE DOSYASI BURADA: " + Application.persistentDataPath);
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindObjectOfType<InventoryController>();
        chests = FindObjectsOfType<Chest>();
    }

    /*public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            inventorySaveData = inventoryController.GetInventoryItems(),
            chestSaveData = GetChestsState()
        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }*/

    public void SaveGame()
    {
        SaveData saveData = new SaveData();

        // 1. ÖNEMLİ ADIM: Eğer önceden bir save dosyası varsa önce onu oku 
        // (Böylece diğer sahnelerin kaydedilmiş konumlarını silmemiş oluruz)
        if (File.Exists(saveLocation))
        {
            saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
        }

        // Listelerin null gelme ihtimaline karşı güvenlik önlemi
        if (saveData.scenePositions == null) saveData.scenePositions = new List<ScenePositionData>();

        // 2. ADIM: Şu an içinde bulunduğumuz sahnenin adını ve oyuncunun konumunu al
        string currentSceneName = SceneManager.GetActiveScene().name;
        Vector3 currentPlayerPos = GameObject.FindGameObjectWithTag("Player").transform.position;

        // 3. ADIM: Bu sahne daha önce listeye eklenmiş mi kontrol et
        ScenePositionData currentSceneData = saveData.scenePositions.FirstOrDefault(s => s.sceneName == currentSceneName);

        if (currentSceneData != null)
        {
            // Sahne zaten listede var, o zaman sadece konumunu güncelle
            currentSceneData.position = currentPlayerPos;
        }
        else
        {
            // Sahne listede yok, yeni bir kayıt olarak listeye ekle
            saveData.scenePositions.Add(new ScenePositionData { sceneName = currentSceneName, position = currentPlayerPos });
        }

        // Envanter ve sandıkları kaydet
        saveData.inventorySaveData = inventoryController.GetInventoryItems();
        saveData.chestSaveData = GetChestsState();

        // Dosyaya yaz
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }

    /*public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            // --- SENİN TELEPORTMANAGER SİSTEMİNE UYARLANMIŞ KISIM ---
            // Eğer TeleportManager içinde bir spawn ID varsa (yani kapıdan geldiysek)
            if (!string.IsNullOrEmpty(TeleportManager.targetSpawnId))
            {
                // Sahnede o ID'ye sahip obje ismini bul (Örn: "SpawnFromCastle")
                GameObject spawnObj = GameObject.Find(TeleportManager.targetSpawnId);
                
                if (spawnObj != null)
                {
                    // Karakteri o objenin pozisyonuna yerleştir
                    GameObject.FindGameObjectWithTag("Player").transform.position = spawnObj.transform.position;
                }
                
                // İşimiz bittiği için hafızayı temizle ki oyunu kapatıp açınca hata olmasın
                TeleportManager.targetSpawnId = ""; 

                // Yeni sahneye girdiğimiz için yeni konumu anında kaydet
                SaveGame(); 
            }
            else
            {
                // Eğer TeleportManager boşsa (yani ana menüden Load Game tuşuna bastıysak)
                // Karakteri doğrudan eski save dosyasındaki koordinatına koy
                GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;
            }
            // --------------------------------------------------------

            // Envanter ve sandıkları yükle
            inventoryController.SetInventoryItems(saveData.inventorySaveData);
            LoadChestStates(saveData.chestSaveData);
        }
        else
        {
            SaveGame();
            inventoryController.SetInventoryItems(new List<InventorySaveData>());
        }
    }*/

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            if (saveData.scenePositions == null) saveData.scenePositions = new List<ScenePositionData>();

            string currentSceneName = SceneManager.GetActiveScene().name;

            // ÖNCELİK 1: Oyuncu bu sahneye daha önce girdi mi ve burada bir konumu var mı?
            ScenePositionData savedScenePos = saveData.scenePositions.FirstOrDefault(s => s.sceneName == currentSceneName);

            if (savedScenePos != null)
            {
                // Evet, daha önce buradaymış! En son bıraktığı koordinata ışınla
                GameObject.FindGameObjectWithTag("Player").transform.position = savedScenePos.position;
                
                // Kapı hafızasını temizle çünkü artık ihtiyacımız yok, eski konumuna döndü
                TeleportManager.targetSpawnId = "";
            }
            // ÖNCELİK 2: Eğer bu sahneye İLK DEFA giriyorsa, kapıdan (SpawnPoint) doğsun
            else if (!string.IsNullOrEmpty(TeleportManager.targetSpawnId))
            {
                GameObject spawnObj = GameObject.Find(TeleportManager.targetSpawnId);
                if (spawnObj != null)
                {
                    GameObject.FindGameObjectWithTag("Player").transform.position = spawnObj.transform.position;
                }
                TeleportManager.targetSpawnId = "";
            }

            // Envanter ve sandıkları yükle
            inventoryController.SetInventoryItems(saveData.inventorySaveData);
            LoadChestStates(saveData.chestSaveData);
        }
        else
        {
            SaveGame();
            inventoryController.SetInventoryItems(new List<InventorySaveData>());
        }
    }

       private List<ChestSaveData> GetChestsState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();

        foreach( Chest chest in chests)
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
                chestID = chest.ChestID,
                isOpened = chest.IsOpened
            };
            chestStates.Add(chestSaveData);
        }
        return chestStates;
    }

    private void LoadChestStates(List<ChestSaveData> chestStates)
    {
        foreach(Chest chest in chests)
        {
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(c => c.chestID == chest.ChestID);

            if( chestSaveData != null)
            {
                chest.SetOpened(chestSaveData.isOpened);
            }
        }
    }
}
