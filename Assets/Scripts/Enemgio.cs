using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemgio : MonoBehaviour
{
    public GameObject ROBOT;

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = ROBOT.transform.position - transform.position;
        if (direction.x >= 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        else transform.localScale = new Vector3(-1.0f,1.0f,1.0f);
    }
}
