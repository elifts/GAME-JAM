using Unity.VisualScripting;
using UnityEngine;

public class clockpuzzel : MonoBehaviour
{
    public float bighands;
    public float smolhands;
    public bool bighan;
    public bool smolhan;
    public timer clock;
    public bool locks;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void bighand()
    {
        bighands = bighands + 10;
        if(bighands >= 120)
        {
            bighands = 0;
        }else if(bighands == 110)
        {
            bighan = true;
            finish();
        }
        else
        {
            bighan = false;
        }
    }

    public void smolhand()
    {
        smolhands = smolhands + 10;
        if (smolhands >= 120)
        {
            smolhands = 0;
        }
        else if (smolhands == 50)
        {
            smolhan = true;
            finish();
        }
        else 
        {
            smolhan = false; 
        }
    }
    public void finish()
    {
        if(smolhan && bighan && !locks)
        {
            clock.increaseLvl();
            locks = true;
        }
    }
    
}
