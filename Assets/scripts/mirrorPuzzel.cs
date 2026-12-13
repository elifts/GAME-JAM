using Unity.Mathematics;
using UnityEngine;

public class mirrorPuzzel : MonoBehaviour
{
    public mirrorPuzzel otherscript;
    public GameObject[] buttons;
    public Vector3[] rotationss;
    public GameObject laser;
    public Animator finish;
    public GameObject hill;
    public GameObject hit;
    public Material glow;
    public int selected;
    public timer clock;
    public int correct;
    public bool crect;
    public bool last;
    public bool trig;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (last)
        {
            glow.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (otherscript)
        {
            if (otherscript.crect && hit.activeInHierarchy)
            {
                laser.SetActive(true);
            }
            else
            {
                laser.SetActive(false);
            }
        }
    }
    public void hits(GameObject hitss)
    {
        hill = hitss;
        if (buttons[0] == hill)
        {
            this.transform.rotation = Quaternion.Euler(rotationss[0]);
            selected = 0;
        }
        else if (buttons[1] == hill)
        {
            this.transform.rotation = Quaternion.Euler(rotationss[1]);
            selected = 1;
        }
        else if (buttons[2] == hill)
        {
            this.transform.rotation = Quaternion.Euler(rotationss[2]);
            selected = 2;
        }
        else if (buttons[3] == hill)
        {
            this.transform.rotation = Quaternion.Euler(rotationss[3]);
            selected = 3;
        }
        if(correct == selected)
        {
            crect = true;
        }
        else
        {
            crect = false;
        }
        if(laser.activeInHierarchy && crect && last && !trig)
        {
            glow.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.007843137255f, 0, 0) * 3.48854f);
            finish.SetBool("open", true);
            clock.increaseLvl();
            clock.increaseLvl();
            trig = true;
        }
    }
}
