using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject Box = collision.gameObject;
        if(Box.CompareTag("Box"))
        {
            Destroy(Box);
        }
    }
}
