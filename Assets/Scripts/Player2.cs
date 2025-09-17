using UnityEngine;

public class Ball : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float Speed;
    public Rigidbody2D body;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float x = 0, y = 0;
        if (Input.GetKey(KeyCode.I))
        {
            y = 1;
        }
        if (Input.GetKey(KeyCode.K))
        {
            y = -1;
        }
        if (Input.GetKey(KeyCode.L))
        {
            x = 1;
        }
        if (Input.GetKey(KeyCode.J))
        {
            x = -1;
        }
        body.linearVelocity = new Vector2(x * Speed, y * Speed);
    }
}