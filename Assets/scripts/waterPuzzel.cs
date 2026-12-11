using UnityEngine;

public class waterPuzzel : MonoBehaviour
{
    public string holding;
    public Animator water;
    public Animator key;
    public bool fullbucket;
    public bool triggered;
    public timer clocktimer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void fill()
    {
        if(holding == "Bucket" && fullbucket && !triggered)
        {
            water.SetBool("water", true);
            key.SetBool("water", true);
            triggered = true;
            clocktimer.increaseLvl();

        }
    }
}
