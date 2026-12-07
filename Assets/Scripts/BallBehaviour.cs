using System.Security.Cryptography;
using TMPro;
using TMPro;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class BallBehaviour : MonoBehaviour
{

    Rigidbody2D rb;
    float speed = 5f;

    public float minY = -3.3f;
    public float maxVelocity = 15f;

    public int score;
    int lives = 5;
    public int BoxDestroy;

    public TMP_Text ScoreText;
    public GameObject[] livesImage;
    public GameObject GameOverPanel;

    void Start()
    {
        score = 0;
        BoxDestroy = 0;
        ScoreText.text = score.ToString();
        rb = GetComponent<Rigidbody2D>();

        float launchAngle = UnityEngine.Random.Range(-20f, 20f);
        Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) * Vector3.up;
        rb.AddForce(initialDirection.normalized * speed, ForceMode2D.Impulse);

        GameOverPanel.SetActive(false);

    }

    public void Restart()
    {
        print("test");
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GameOver()
    {

        GameOverPanel.SetActive(true);
        Destroy(gameObject);
    }

    public void Update()
    {
        if (lives == 0)
        {
            GameOver();
        }
       

    }


    public void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Box":
                Destroy(collision.gameObject);
                score += 10;
                ScoreText.text = score.ToString();
                BoxDestroy += 1;
                break;

            case "Dead":
                transform.position = new Vector3(0, -2.2f);
                lives--;
                livesImage[lives].SetActive(false);
                break;

        }
    }
}

