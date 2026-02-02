using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;

#if UNITY_EDITOR
using UnityEditor;
#endif
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TMP_InputField nameInput;
    public string playerName;

    public TextMeshProUGUI bestScoreText;
    


    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void PlayerName()
    {
        playerName = nameInput.text;
        Debug.Log("Hi! " + playerName);
    }
 

    public void QuitGame()
    {

#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif

    }




}
