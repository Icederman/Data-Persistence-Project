using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public class MainManager : MonoBehaviour
{
    public static MainManager Instance;

    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public Text bestScoreText;
    public GameObject GameOverText;
    
    private bool m_Started = false;
    private int currentScore;
    public int bestScore;
    public string playerName;

    private bool m_GameOver = false;

    // Start is called before the first frame update
    void Start()
    {
        bestScoreText.text = "Best Score:  :0";
        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);
        
        int[] pointCountArray = new [] {1,1,2,2,5,5};
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        currentScore += point;
        ScoreText.text = $"Score : {currentScore}";
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }


    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);
        bestScore = currentScore;
        playerName = NameManager.Instance.playerName;
        LoadGame();
        bestScoreText.text = "Best Score : " + playerName + " : " + bestScore;
        SaveGame();
    }

    [System.Serializable]
    public class SavedData
    {
        public int bestScore;
        public string playerName;
    }



    public void SaveGame()
    {
        SavedData data = new SavedData();
        data.bestScore = bestScore;
        data.playerName = playerName;
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);


    }

    public void LoadGame()
    {
        string path = Application.persistentDataPath + "/savefile.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(Application.persistentDataPath + "/savefile.json");
            SavedData data = JsonUtility.FromJson<SavedData>(json);

            if (data.bestScore >= bestScore)
            {
                bestScore = data.bestScore;
                playerName = data.playerName;

            }


        }


    }


}
