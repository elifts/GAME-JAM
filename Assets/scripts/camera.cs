using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class camera : MonoBehaviour
{


    public float RotateSpeed;
    public InputActionAsset InputActions;
    private InputAction M_LookAction;
    public Vector2 M_Look;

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
        
        M_LookAction = InputSystem.actions.FindAction("Look");
        Cursor.lockState = CursorLockMode.Locked;

    }

    void Update()
    {
        
        M_Look = M_LookAction.ReadValue<Vector2>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rotating();
    }

    private void rotating()
    {

        float x = transform.localEulerAngles.x;
        x = x > 180 ? x - 360 : x;

        x = Mathf.Clamp(x - M_Look.y * RotateSpeed * Time.fixedDeltaTime, -90, 90);

        transform.localRotation = Quaternion.Euler(x, 0, 0);

    }
}
