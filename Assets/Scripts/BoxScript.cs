using UnityEngine;

public class BoxScript : MonoBehaviour
{
    private Transform position;
   public void DeleteThis()
    {
        Destroy(this.gameObject);
    }

    public void Awake()
    {
        position = transform;
    }

    private void Update()
    { 
    }
}