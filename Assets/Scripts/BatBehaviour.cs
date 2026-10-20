using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    float speed = 5f;

    void Update()
    {

        transform.localPosition += new Vector3(Input.GetAxis("Horizontal"), 0, 0) * speed * Time.deltaTime;

        /*if ((Input.GetKey(KeyCode.LeftArrow)) && gameObject.name == "Bat")
        {
            transform.localPosition += Vector3.left * speed * Time.deltaTime;
        }
        else if ((Input.GetKey(KeyCode.RightArrow)) && gameObject.name == "Bat")
        {
            transform.localPosition += Vector3.right * speed * Time.deltaTime;
        }*/
    }
}