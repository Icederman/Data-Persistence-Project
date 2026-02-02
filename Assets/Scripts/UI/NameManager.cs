using UnityEngine;
using TMPro;
using System.IO;
using static MainManager;

public class NameManager : MonoBehaviour
{
    public static NameManager Instance;

    public TMP_InputField nameInput;
    public string playerName;

    public TextMeshProUGUI bestScoreText;

    public int highScore;

    private void Awake()
    {
        LoadGame();
        bestScoreText.text = "Best Score: : " + highScore;
      
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


  

    public void PlayerName()
    {
        playerName = nameInput.text;
        Debug.Log("Hi! " + playerName);
    }
    

  

    public void LoadGame()
    {
        string path = Application.persistentDataPath + "/savefile.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(Application.persistentDataPath + "/savefile.json");
            SavedData data = JsonUtility.FromJson<SavedData>(json);

            highScore = data.bestScore;
        }
    }

}