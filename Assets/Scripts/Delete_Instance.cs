using Unity.VisualScripting;
using UnityEngine;

public class Delete_Instance : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private KeyCode key;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(key))
        {
            Destroy(gameObject);
        }
    }
}
