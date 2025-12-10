using UnityEngine;
using UnityEngine.SceneManagement;
public class menu : MonoBehaviour
{
    private GameManager gameManager;
    public GameObject Panel;

    public void PlayGame()
    {
        //currentScore = 0;
        gameManager = Object.FindFirstObjectByType<GameManager>();
        gameManager.LoadNextLevel();
    }

    public void Instructions()
    {
        bool isActive = Panel.activeSelf;
        if (Panel != null)
        {
            Panel.SetActive(!isActive);
        }
    }
    

    public void SetVolume(float v)
{
    AudioListener.volume = v;
}

}
