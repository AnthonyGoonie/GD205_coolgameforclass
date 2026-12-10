using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEditor.Experimental.GraphView;
public class ShakeGlobe : MonoBehaviour
{
    InputAction cursorAction;
    InputAction clickAction;

    public float shakeDuration = 0.5f;
    public float shakeStrength = 2f;
    public float shakeSpeed = 10f;
    private float shakeTimer = 0f;
    private Vector3 startPos;
    public TextMeshProUGUI text;
    public int score = 0;
    public Animator anim;

    void Start()
    {
        cursorAction = InputSystem.actions.FindAction("Point");
        clickAction = InputSystem.actions.FindAction("Attack");

        startPos = transform.position;
    }

    void Update()
    {
        text.text = "score: " + score;

        Ray beam = Camera.main.ScreenPointToRay(
            cursorAction.ReadValue<Vector2>());

        RaycastHit beamHit = new RaycastHit();

        if (clickAction.WasPressedThisFrame())
        {
            Debug.Log("YO");
            if (Physics.Raycast(beam, out beamHit))
            {
                if (beamHit.collider.transform.CompareTag("Dome"))
                {
                    Debug.Log("Globe clicked!");
                    shakeTimer = shakeDuration;
                    anim.SetTrigger("Fall");
                    score++;
                }
            }
        }

        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;

            float yOffset =
                Mathf.Sin(Time.time * shakeSpeed) * shakeStrength;

            transform.position =
                startPos + new Vector3(0, yOffset, 0);
        }
        else
        {
            transform.position = startPos;
        }
    }
}
