using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Score : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioClip sound;
    public Text chanceText; 
    public Text scoreText;
    private int Best_Record;
    public Text Record;
    public static int score = 0;
    public static int chances = 3;
    public GameObject ball;
    public GameObject subMenuPanel;
    private void OnCollisionEnter2D(Collision2D other)
    {
        SoundManager.Instance.PlaySound(sound);
        if(other.gameObject.tag == "Floor")
        {
            chances--;
            scoreText.text = "Your score is: " + score;
            if (chances <= 0)
            {
                Time.timeScale = 0;
                subMenuPanel.SetActive(!subMenuPanel.activeSelf);
                if (score > Best_Record)
                {
                    StreamWriter sw = new StreamWriter("D://Saved_Games/Game2.txt");
                    sw.WriteLine(score);
                    sw.Flush();
                    sw.Close();
                }
                chanceText.text = "You lost!";
                return;
            }
            chanceText.text = "Continue. Your chances are: " + chances;
        }
        if(/*other.gameObject.tag == "Roof" ||*/ other.gameObject.tag == "Right_Wall" || other.gameObject.tag == "Left_Wall")
        {
            score++;
            scoreText.text = "Your score is: " + score;
            chanceText.text = "Continue. Your chances are: " + chances;
        }
    }
    void Start()
    {
        try
        {
            StreamReader sr = new StreamReader("D://Saved_Games/Game2.txt");
            Best_Record = Convert.ToInt32(sr.ReadLine());
            sr.Close();
            Record.text = "Your best record is: " + Best_Record;
        }
        catch (Exception)
        {
            StreamWriter sw = new StreamWriter("D://Saved_Games/Game2.txt");
            sw.WriteLine(0);
            sw.Flush();
            sw.Close();
            Best_Record = 0;
            Record.text = "Your best record is: " + Best_Record;
        }
        chanceText.text = "Play! Your chances are: " + chances;
        scoreText.text = "Your score is: " + score;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Restart()
    {
        Time.timeScale = 1;
        score = 0;
        chances = 3;
        SceneManager.LoadScene("Soccer");
    }
    public void Quit()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}