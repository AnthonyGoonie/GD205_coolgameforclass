using UnityEngine;
using UnityEngine.InputSystem;

public class PrimitiveMove : MonoBehaviour
{
    InputAction moveAction;
    Vector3 startPosition;

    public float enemySpeed = 1.5f;
    public Transform enemy;

    public float targetTime = 5f;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        startPosition = transform.position;
    }

    void Update()
    {
        Vector2 move = moveAction.ReadValue<Vector2>();

        if (moveAction.WasPressedThisFrame())
        {
            transform.position += new Vector3(move.x, 0f, move.y);
        }

        ChasePlayer();

        if (Vector3.Distance(transform.position, enemy.position) < 1f)
        {
            transform.position = startPosition;
        }

        targetTime -= Time.deltaTime;
        if (targetTime <= 0f)
        {
            targetTime = 5f;
        }
    }

    void ChasePlayer()
    {
        Vector3 direction = (transform.position - enemy.position).normalized;
        enemy.position += direction * enemySpeed * Time.deltaTime;
    }
}
