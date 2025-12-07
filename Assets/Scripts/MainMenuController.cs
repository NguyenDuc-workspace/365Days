using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    
    public void BamNutStart()
    {
        
        SceneManager.LoadScene("GamePlay");
    }

    
    public void BamNutLoad()
    {
        Debug.Log("Đang tải game...");
    }

    
    public void BamNutOption()
    {
        Debug.Log("Mở Option");
    }

    
    public void BamNutExit()
    {
        Debug.Log("Thoát game");
        Application.Quit();
    }
}