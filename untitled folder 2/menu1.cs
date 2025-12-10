using UnityEngine;
using UnityEngine.SceneManagement;
public class menu1 : MonoBehaviour
{
    private GameManager gameManager;
    public GameObject Panel;

    public void Pause()
    {
        bool isActive = Panel.activeSelf;
        if (Panel != null)
        {
            Panel.SetActive(!isActive);
            if (!isActive)
            {
                    Time.timeScale = 0; // pause  
            }
            else Time.timeScale = 1; // unpause  
        }
    }

    

}
