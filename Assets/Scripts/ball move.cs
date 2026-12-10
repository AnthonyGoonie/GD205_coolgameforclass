using UnityEngine;
using UnityEngine.InputSystem;

public class AlienPaul : MonoBehaviour
{
    InputAction moveAction;
    InputAction lookAction;

    public float moveSpeed = 1f;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("look");
    }

    void FixedUpdate()
    {
        Vector2 rawMove = moveAction.ReadValue<Vector2>();

        Vector3 directionMove = new Vector3(rawMove.x, 0f, rawMove.y);

        GetComponent<Rigidbody>().AddRelativeForce(directionMove * moveSpeed);

        if (rawMove == Vector2.zero)
        {
            GetComponent<Rigidbody>().Sleep();
        }
    }

    void Update()
    {
        Vector2 rawLook = lookAction.ReadValue<Vector2>();

        Vector3 look = new Vector3(rawLook.y, rawLook.x, 0f);

        transform.Rotate(look);
    }

    void OnCollisionEnter(Collision colReport)
    {
        if (colReport.gameObject.CompareTag("Enemy"))
        {
            Destroy(colReport.gameObject);
        }
    }
}