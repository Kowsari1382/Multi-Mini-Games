using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioSource mySource;
    public static SoundManager Instance { get; private set; }
    public static bool Background_Sound = true;
    public static bool Effect_Sound = true;
    AudioSource myAudio;
    void Start()
    {
        myAudio = GetComponent<AudioSource>();
        if (Background_Sound)
        {
            myAudio.loop = true;
            myAudio.Play();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    public void PlaySound(AudioClip clip)
    {
        if(Effect_Sound)
        mySource.PlayOneShot(clip);
    }
    public void Change_Background_Sound()
    {
        if (Background_Sound)
        {
            Background_Sound = false;
            myAudio.loop = false;
            myAudio.Stop();
        }
        else
        {
            Background_Sound = true;
            myAudio.loop = true;
            myAudio.Play();
        }
    }
    public void Change_Effect_Sound()
    {
        if (Effect_Sound)
        {
            Effect_Sound = false;
        }
        else
        {
            Effect_Sound = true;
        }
    }
}
