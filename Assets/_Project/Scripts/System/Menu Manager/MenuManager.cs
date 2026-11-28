using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject creditsPanel;

    public GameObject mainPanel;

    void Start()
    {
        creditsPanel.SetActive(false);
    }

    public void PlayGame() => SceneManager.LoadScene("SCN_Gameplay_1");

    public void ExitGame() => Application.Quit();

    public void Credits()
    {
        creditsPanel.SetActive(true);
        
        mainPanel.SetActive(false);
    }

    public void Back()
    {
        creditsPanel.SetActive(false);
        
        mainPanel.SetActive(true);
    }
}
