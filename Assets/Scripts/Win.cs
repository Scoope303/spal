using UnityEngine;

public class Win : MonoBehaviour
{

    public BallBehaviour ball;
    public BrickSpawner Spawner;

    public GameObject Winscreen;

    private void Start()
    {
        Winscreen.SetActive(false);
    }
    void Update()
    {
        if (ball.BoxDestroy == Spawner.Boxtotal && Spawner.Finish == true)
        {
            Winscreen.SetActive(true);
        }

    }
}

// tried to make a win screen but couldnt get it working