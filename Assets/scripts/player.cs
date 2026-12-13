using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    public InputActionAsset InputActions;
    public InputAction clickAT;
    public InputAction click1;
    public InputAction click2;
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
    public ParticleSystem adawdawd;
    public AudioSource adawdawds;
    public GameObject Hammer;
    public GameObject wrench;
    public GameObject key1obj;
    public GameObject key2obj;
    public GameObject coals;
    public GameObject bukets;
    public GameObject buketss;

    public bool fullbucket;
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
        click1 = InputSystem.actions.FindAction("Previous");
        click2 = InputSystem.actions.FindAction("Next");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (click1.IsPressed())
        {
            holding = "tool1";
        }else if (click2.IsPressed())
        {
            holding = "tool2";
        }

        if (holding == "tool1")
            wrench.SetActive(true);
        else
            wrench.SetActive(false);

        if (holding == "tool2")
            Hammer.SetActive(true);
        else
            Hammer.SetActive(false);

        if (holding == "Key")
            key1obj.SetActive(true);
        else
            key1obj.SetActive(false);

        if (holding == "Key (1)")
            key2obj.SetActive(true);
        else
            key2obj.SetActive(false);

        if (holding == "coal")
            coals.SetActive(true);
        else
            coals.SetActive(false);

        if (holding == "Bucket")
            buketss.SetActive(true);
        else
            buketss.SetActive(false);
        Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit HitInfo, distance);
        if(HitInfo.collider.gameObject == null)
        {
            Debug.Log("AIR");
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "Coal" && !clicking)
        {
            coal++;
            clicking = true;
            holding = "coal";
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "Furnace" && !clicking && holding == "coal")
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
            fullbucket = false;
            
        } 
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "WATERPUZZEL 1" && !clicking && fullbucket)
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
            HitInfo.collider.gameObject.transform.Rotate(new Vector3(0, 30,0));
            colldpuzel.bighand();
            clicking = true;
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "smolhand" && !clicking)
        {
            clicking = true;
            colldpuzel.smolhand();
            HitInfo.collider.gameObject.transform.Rotate(new Vector3(0, 30, 0));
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
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "FIX1" && !clicking && holding == "tool1")
        {
            HitInfo.collider.gameObject.SetActive(false);
            adawdawd = HitInfo.collider.gameObject.GetComponentInParent<ParticleSystem>();
            adawdawd.Stop();
            clicking = true;
            adawdawds = HitInfo.collider.gameObject.GetComponentInParent<AudioSource>();
            adawdawds.Stop();
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "FIX2" && !clicking && holding == "tool2")
        {
            HitInfo.collider.gameObject.SetActive(false);
            adawdawd = HitInfo.collider.gameObject.GetComponentInParent<ParticleSystem>();
            adawdawd.Stop();
            clicking = true;
            adawdawds = HitInfo.collider.gameObject.GetComponentInParent<AudioSource>();
            adawdawds.Stop();
            
        }
        else if (clickAT.IsPressed() && HitInfo.collider.gameObject.name == "FIX2" && !clicking && holding == "Bucket" || clickAT.IsPressed() && HitInfo.collider.gameObject.name == "Plane (1)wadawdawd" && !clicking && holding == "Bucket")
        {
            fullbucket = true;
            bukets.SetActive(true);
        }



        if (!clickAT.IsPressed())
        {
            clicking = false;
        }
        waterPuzzel.holding = holding;
    }
}
