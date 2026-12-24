using UnityEngine;

public class Slime : MonoBehaviour
{
    public GameManager manager;

    private Rigidbody2D rb;
    private bool isHit = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        float x = Random.Range(-3f, 3f);
        float y = Random.Range(9f, 12f);
        rb.linearVelocity = new Vector2(x, y);

        Destroy(gameObject, 5f);
    }

    public void Feed()
    {
        if (isHit == true) return;

        isHit = true;

        rb.linearVelocity = new Vector2(0, -3f);

        manager.HitSlime();

        Destroy(gameObject, 1.5f);
    }
}