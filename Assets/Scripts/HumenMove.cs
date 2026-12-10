using UnityEngine;
using UnityEngine.InputSystem;
public class HumenMove : MonoBehaviour


{
    public InputAction _moveAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 move = _moveAction.ReadValue<Vector2>();
        GetComponent<Animator>().SetFloat("WalkPara", move.y);

    }
}
