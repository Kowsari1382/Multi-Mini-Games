using UnityEngine;

public class Player1 : MonoBehaviour
{
    public float Speed;
    public Rigidbody2D body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        body.linearVelocity = new Vector2(h * Speed, v * Speed);
    }
}