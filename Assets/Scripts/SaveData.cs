using UnityEngine;
using System.Collections.Generic;

/*[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;
    public List<InventorySaveData> inventorySaveData;
    public List<ChestSaveData> chestSaveData;
}*/

[System.Serializable]
public class ChestSaveData
{
    public string chestID;
    public bool isOpened;
}

// YENI KISIM gemini

[System.Serializable]
public class ScenePositionData
{
    public string sceneName; // Sahnenin adı (Örn: "ForestScene")
    public Vector3 position; // Oyuncunun o sahnedeki son konumu
}

// Mevcut SaveData sınıfını bu şekilde GÜNCELLE:
[System.Serializable]
public class SaveData
{
    // Eski "public Vector3 playerPosition;" satırını sildik! Yerine bunu yazdık:
    public List<ScenePositionData> scenePositions = new List<ScenePositionData>();
    
    public List<InventorySaveData> inventorySaveData;
    public List<ChestSaveData> chestSaveData;
}