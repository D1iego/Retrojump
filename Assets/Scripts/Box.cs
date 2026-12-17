using JetBrains.Annotations;
using UnityEngine;

public class Box : MonoBehaviour
{
    public GameObject[] posiblesDrops;
    public float probabilidadDrop = 0.7f;
    private bool destruccion = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Bullet") && !destruccion)
        {
            Destruir();
        }
                
    }

    public void Destruir()
    {
        destruccion = true;

        if(Random.value < probabilidadDrop && posiblesDrops.Length >0)
        {
            int index = Random.Range(0, posiblesDrops.Length);
            Instantiate(posiblesDrops[index], transform.position, Quaternion.identity);

        }
        Destroy(gameObject);
    }
}
