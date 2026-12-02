using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BrickSpawner : MonoBehaviour
{
    public float width = 15f;
    public float height = 6f;
    public GameObject brickPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateBricks();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void CreateBricks()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Vector3 position = new Vector3(transform.position.x + i, transform.position.y + j * 1.2f, 0);
                GameObject g0 = Instantiate(brickPrefab, position, Quaternion.identity);
                g0.SetActive(true);
            }

    
        }

        void Restart()
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}