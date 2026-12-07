using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    public InputActionAsset InputActions;
    public InputAction clickAT;
    public Ray ray;
    public float distance;
    public LayerMask mask;
    public int coal;
    public bool clicking;
    public timer clockscript;
    public Arrow_puzzle arrowscrip;
    public Light_puzzel lightsccriol;
    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        clickAT = InputSystem.actions.FindAction("Attack");

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit HitInfo, distance);
        Debug.Log(HitInfo.collider.gameObject.name);
        if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "Coal" && !clicking && coal < 3)
        {
            coal++;
            clicking = true;
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "Furnace" && !clicking && coal > 0)
        {
            coal--;
            clicking = true;
            clockscript.max();
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "ArrowLeft" && !clicking || clickAT.IsPressed() && HitInfo.collider.gameObject.name == "ArrowUp" && !clicking || clickAT.IsPressed() && HitInfo.collider.gameObject.name == "ArrowRight" && !clicking || clickAT.IsPressed() && HitInfo.collider.gameObject.name == "ArrowDown" && !clicking)
        {
            clicking = true;
            arrowscrip.hit = HitInfo.collider.gameObject;
            arrowscrip.arrowpress();
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name[..^1] == "But" && !clicking)
        {
            clicking = true;
            lightsccriol.hit = HitInfo.collider.gameObject;
            lightsccriol.butonpress();
        }
        if (!clickAT.IsPressed())
        {
            clicking = false;
        }
        
    }
}
