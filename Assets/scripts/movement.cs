using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.UIElements.InputSystem;

public class movement : MonoBehaviour
{
    public Rigidbody rigid;
    public InputActionAsset InputActions;

    public float RotateSpeed;
    public float speed;

    private InputAction M_MoveAction;
    private InputAction M_LookAction;

    private Vector2 M_Move;
    public Vector2 M_Look;

    public bool walk;

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        M_MoveAction = InputSystem.actions.FindAction("Move");
        M_LookAction = InputSystem.actions.FindAction("Look");

        rigid = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        M_Move = M_MoveAction.ReadValue<Vector2>();
        M_Look = M_LookAction.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        walking();
        rotating();
        if (!walk)
        {
            rigid.linearVelocity = new Vector3(0, 0, 0);
        }
        
        
    }

    public void walking()
    {
        rigid.MovePosition(rigid.position + transform.forward * M_Move.y * speed * Time.fixedDeltaTime);
        rigid.MovePosition(rigid.position + transform.right * M_Move.x * speed * Time.fixedDeltaTime);
    }

    private void rotating()
    {

        float rotatingAmount = M_Look.x * RotateSpeed * Time.fixedDeltaTime;
        Quaternion deltaRotation = Quaternion.Euler(0, rotatingAmount, 0);
        rigid.MoveRotation(rigid.rotation * deltaRotation);

    }

}
