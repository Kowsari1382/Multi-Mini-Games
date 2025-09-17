using System.IO;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class Destroy_Drop : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioClip sound;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Satl")
        {
            SoundManager.Instance.PlaySound(sound);
            Water_Drop.score++;
            Destroy(gameObject);
        }
        else if (other.gameObject.tag == "Floor")
        {
            SoundManager.Instance.PlaySound(sound);
            Water_Drop.chances--;
            if(Water_Drop.chances <= 0)
            {
                Time.timeScale = 0;
                if (Water_Drop.score > Water_Drop.Best_Record)
                {
                    StreamWriter sw = new StreamWriter("D://Saved_Games/Game1.txt");
                    sw.WriteLine(Water_Drop.score);
                    sw.Flush();
                    sw.Close();
                }
            }
            Destroy(gameObject);
        }
    }
}