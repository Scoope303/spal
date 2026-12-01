using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UIElements;

public class BallBehaviour : MonoBehaviour
{

    Rigidbody2D rb;
    float speed = 5f;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        float launchAngle = UnityEngine.Random.Range(-20f, 20f); // degrees
        Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) * Vector3.up;
        rb.AddForce(initialDirection.normalized * speed, ForceMode2D.Impulse);

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Box":
                Destroy(collision.gameObject);
                break;


        }
    }
}
