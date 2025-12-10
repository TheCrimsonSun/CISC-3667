using UnityEngine;
using TMPro;

public class Data : MonoBehaviour
{
    public static Data Instance { get; private set; }

    // persistent values
    public int highScore = 0;
    public TMP_InputField name;
    public string playerName = "Player";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    void setScore(int score)
    {
        highScore += score;
    }

    public void SetName()
{
    string playerName = name.text;
    Data.Instance.playerName = playerName;
}

}
