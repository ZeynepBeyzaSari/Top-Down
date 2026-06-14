using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menuCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            menuCanvas.SetActive(!menuCanvas.activeSelf);
        }
    }
    public void ReturnToMainMenu()
    {
        // Önemli: Eğer Tab menüsünü açtığında oyunu durduruyorsan (Time.timeScale = 0),
        // Ana menüye dönerken zamanı tekrar normal akışına (1) döndürmelisin. 
        // Yoksa Ana Menüdeki buton animasyonları donuk kalır.
        Time.timeScale = 1f; 

        menuCanvas.SetActive(false);
        
        // Ana menü sahnenizin tam adı neyse onu yazın (örneğin "MainMenu")
        SceneManager.LoadScene("MainMenu"); 
    }
}
