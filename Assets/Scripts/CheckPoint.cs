using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    public bool checkpintActive = false;

    public Sprite spriteActive;
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && checkpintActive)
        {
            ActiveCheckPoint();
        }
    }

    public void ActiveCheckPoint()
    {

    }
}
