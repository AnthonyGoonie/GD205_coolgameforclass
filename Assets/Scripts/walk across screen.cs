using UnityEngine;

public class CyclopsWalk : MonoBehaviour
{
    public float speed = 10f;

    private float timer = 0f;
    private bool movingLeft = true;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        Vector3 direction = movingLeft ? Vector3.left : Vector3.right;
        rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);

        if (timer >= 10f)
        {
            movingLeft = !movingLeft;
            timer = 0f;
        }
    }
}