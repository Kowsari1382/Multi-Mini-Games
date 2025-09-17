using System;
using System.Collections;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Water_Drop : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject Drop;
    public static int score = 0;
    public static int chances = 3;
    public static int Best_Record;
    public Text Record;
    public Text scoreText;
    public Text chancesText;
    public GameObject subMenuPanel;
    void Start()
    {
        try
        {
            StreamReader sr = new StreamReader("D://Saved_Games/Game1.txt");
            Best_Record = Convert.ToInt32(sr.ReadLine());
            sr.Close();
            Record.text = "Your best record is: " + Best_Record;
        }
        catch (Exception)
        {
            StreamWriter sw = new StreamWriter("D://Saved_Games/Game1.txt");
            sw.WriteLine(0);
            sw.Flush();
            sw.Close();
            Best_Record = 0;
            Record.text = "Your best record is: " + Best_Record;
        }
        StartCoroutine(Create_Drop());
        chancesText.text = "Play! Your chances are: " + chances;
        scoreText.text = "Your score is: " + score;
    }

    // Update is called once per frame
    void Update()
    {
        if (chances > 0)
        {
            chancesText.text = "Continue. Your chances are: " + chances;
            scoreText.text = "Your score is: " + score;
        }
        if (chances <= 0)
        {
            //subMenuPanel.SetActive(!subMenuPanel.activeSelf);
            subMenuPanel.SetActive(true);
            chancesText.text = "You lost.";
        }
    }
    IEnumerator Create_Drop()
    {
        while (true)
        {
            float x = UnityEngine.Random.Range(-11.3f, 11.6f);
            Vector3 v3 = new Vector3(x, 2.7f,0f);
            Instantiate(Drop,v3,Quaternion.identity);
            yield return new WaitForSeconds(3);
        }
    }
    public void Restart()
    {
        Time.timeScale = 1;
        score = 0;
        chances = 3;
        SceneManager.LoadScene("Satl_Game");
    }
    public void Quit()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
