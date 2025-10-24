
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuHandler : MonoBehaviour
{
    [SerializeField] 
    public InputField nameInput;
    public Text highScoreText;

    public void OnStartButtonPressed()
    {
        PlayManager.Instance.playerName = nameInput.text;
        SceneManager.LoadScene(1);
    }

    // Start is called before the first frame update
    void Start()
    {
        highScoreText.text = $"Best Score: {PlayManager.Instance.highScoreName}:{PlayManager.Instance.highScore}";
    }
    void Update()
    {

    }
    public void SaveName()
    {
        PlayManager.Instance.playerName = nameInput.text;
    }
    
    public void Exit()
    {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
