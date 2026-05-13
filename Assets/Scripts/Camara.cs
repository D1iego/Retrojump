using UnityEngine;

public class Camara : MonoBehaviour
{
    public GameObject ROBOT;
    // Update is called once per frame
    void Update()
    {
        Vector3 position = transform.position;
        position.x = ROBOT.transform.position.x;
        transform.position = position;
    }
}
