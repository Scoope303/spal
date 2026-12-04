using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class NewMonoBehaviourScript : MonoBehaviour
{
    float speed = 7f;


    void Update()
    {

        transform.localPosition += new Vector3(Input.GetAxis("Horizontal"), 0, 0) * speed * Time.deltaTime;


    }

}