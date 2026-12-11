using UnityEngine;

public class Light_puzzel : MonoBehaviour
{
    public GameObject hit;
    public Animator door;
    public timer clock;
    public bool trig;

    public Material light1mat;
    public Material light2mat;
    public Material light3mat;
    public Material light4mat;
    public Material light5mat;

    public bool lit1;
    public bool lit2;
    public bool lit3;
    public bool lit4;
    public bool lit5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        light1mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        light2mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        light3mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        light4mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        light5mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void butonpress()
    {
        if (hit.name[^1] == '1')
        {
            lit1 = !lit1;
            lit3 = !lit3;
            lit5 = !lit5;
        }
        else if (hit.name[^1] == '2')
        {
            lit2 = !lit2;
            lit4 = !lit4;
            lit5 = !lit5;
        }
        else if (hit.name[^1] == '3')
        {
            lit1 = !lit1;
            lit5 = !lit5;
        }
        else if (hit.name[^1] == '4')
        {
            lit2 = !lit2;
            lit3 = !lit3;
            lit5 = !lit5;
        }
        else
        {
            lit1 = !lit1;
            lit2 = !lit2;
            lit5 = !lit5;
        }
        light1mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        light2mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        light3mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        light4mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        light5mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        if (lit1)
        {
            light1mat.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.3960784314f, 0.05490196078f, 0) * 7.416924f);
        }
        if (lit2)
        {
            light2mat.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.3960784314f, 0.05490196078f, 0) * 7.416924f);
        }
        if (lit3)
        {
            light3mat.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.3960784314f, 0.05490196078f, 0) * 7.416924f);
        }
        if (lit4)
        {
            light4mat.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.3960784314f, 0.05490196078f, 0) * 7.416924f);
        }
        if (lit5)
        {
            light5mat.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.3960784314f, 0.05490196078f, 0) * 7.416924f);
        }
        if(!trig && lit1 && lit2 && lit3 && lit4 && lit5)
        {
            door.SetBool("open", true);
            clock.increaseLvl();
            clock.increaseLvl();
            trig = true;
        }
    }
}
