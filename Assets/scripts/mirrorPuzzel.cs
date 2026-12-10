using Unity.Mathematics;
using UnityEngine;

public class mirrorPuzzel : MonoBehaviour
{
    public GameObject hill;
    public GameObject[] buttons;
    public Vector3[] rotationss;
    public GameObject laser;
    public GameObject hit;
    public bool crect;
    public int correct;
    public int selected;
    public mirrorPuzzel otherscript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (otherscript.crect)
        {
            laser.SetActive(true);
        }
        else
        {
            laser.SetActive(false);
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
    }
}
