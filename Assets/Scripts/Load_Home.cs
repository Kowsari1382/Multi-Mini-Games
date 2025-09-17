using System.Collections;
using UnityEngine;

public class Load_Home : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Load_Scene());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator Load_Scene()
    {
        yield return new WaitForSeconds(3);
        SceneSwitcher.SceneLoader("Login");
    }
}
