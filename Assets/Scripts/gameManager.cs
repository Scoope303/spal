using UnityEngine;
using UnityEngine.UI;

public class gameManager : MonoBehaviour
{

    [SerializeField] GameObject boxSpawner;
    [SerializeField] GameObject box;
    public bool isFormed;
    private int maxBox = 0;
    void Start()
    {
        SpawnBoxes();
    }

    private void SpawnBoxes()
    {
        if (maxBox <= 89)
        {
            Instantiate(box, boxSpawner.transform);
            //Debug.Log(maxBox);
            maxBox++;
            SpawnBoxes();

        }
        //else
        //    boxSpawner.GetComponent<GridLayoutGroup>().

    }
}
