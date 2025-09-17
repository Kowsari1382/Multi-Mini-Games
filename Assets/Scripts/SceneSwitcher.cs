using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public static void SceneLoader(string SceneName)
    {
        Time.timeScale = 1;
        Water_Drop.score = 0;
        Water_Drop.chances = 3;
        Score.score = 0;
        Score.chances = 3;
        SceneManager.LoadScene(SceneName);
    }
}
