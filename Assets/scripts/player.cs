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
    public waterPuzzel waterPuzzel;
    public string holding;
    public Animator Keyanima;
    public Animator gurage;
    public Animator gurage2;
    public spinmaniager spinmager;
    public mirrorPuzzel[] mirrorPuzzell;
    public Animator lockbox;
    public Animator lockbox1;
    public clockpuzzel colldpuzel;
    public timer clocktimer;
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
            holding = "coal";
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "Furnace" && !clicking && coal > 0)
        {
            coal--;
            clicking = true;
            clockscript.max();
            holding = null;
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
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "Bucket" && !clicking)
        {
            clicking = true;
            holding = "Bucket"; //why did i do this     i understand now
            
        } 
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "WATERPUZZEL 1" && !clicking)
        {
            clicking = true;
            waterPuzzel.fill();
        } 
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "Key" && !clicking)
        {
            holding = "Key";
            clicking = true;
            
        } 
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "pipers" && !clicking && holding == "Key")
        {
            Destroy(HitInfo.collider.gameObject.GetComponent<BoxCollider>());
            gurage.SetBool("unlock", true);
            gurage2.SetBool("unlock", true);
            Keyanima.SetBool("unlock", true);
            clicking = true;
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "bigboyhand" && !clicking)
        {
            HitInfo.collider.gameObject.transform.Rotate(new Vector3(0, 15,0));
            colldpuzel.bighand();
            clicking = true;
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "smolhand" && !clicking)
        {
            clicking = true;
            colldpuzel.smolhand();
            HitInfo.collider.gameObject.transform.Rotate(new Vector3(0, 15, 0));
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name[..^2] == "Pipe" && !clicking)
        {
            spinmager.OnClick(HitInfo.collider.gameObject);
            clicking = true;
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name[..^2] == "butttttton" && !clicking)
        {
            for (int i = 0; i < mirrorPuzzell.Length; i++)
            {
                mirrorPuzzell[i].hits(HitInfo.collider.gameObject);
                Debug.Log(i);
            }
                
            clicking = true;
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "Key (1)" && !clicking)
        {
            holding = "Key (1)";
            clicking = true;
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "lock" && !clicking && holding == "Key (1)")
        {

            lockbox.SetBool("unlock", true);
            lockbox1.SetBool("unlock", true);
            clicking = true;

        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "BIGREDBUTTON" && !clicking)
        {

            clocktimer.increaseLvl();
            clicking = true;

        }

        if (!clickAT.IsPressed())
        {
            clicking = false;
        }
        waterPuzzel.holding = holding;
    }
}
