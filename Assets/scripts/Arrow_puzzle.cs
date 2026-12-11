using System.Collections;
using UnityEngine;

public class Arrow_puzzle : MonoBehaviour
{
    public GameObject hit;
    public Animator ArrowUpAnimation;
    public Animator ArrowLeftAnimation;
    public Animator ArrowRightAnimation;
    public Animator ArrowDownAnimation;
    public int[] code;
    public int digit;
    public timer clock;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void arrowpress()
    {
        
        if (hit.name == "ArrowUp")
        {
            ArrowUpAnimation.SetBool("click", true);
            input(1);
            
        }
        if (hit.name == "ArrowRight")
        {
            ArrowRightAnimation.SetBool("click", true);
            input(2);
            
        }
        if (hit.name == "ArrowLeft")
        {
            ArrowLeftAnimation.SetBool("click", true);
            input(4);
            
        }
        if (hit.name == "ArrowDown")
        {
            ArrowDownAnimation.SetBool("click", true);
            input(3);
            
        }
        StartCoroutine(Stop());
    }
    IEnumerator Stop()
    {
        yield return new WaitForSeconds(.1f);
        ArrowDownAnimation.SetBool("click", false);
        ArrowLeftAnimation.SetBool("click", false);
        ArrowUpAnimation.SetBool("click", false);
        ArrowRightAnimation.SetBool("click", false);
    }


    public void input(int inputs)
    {
        if(inputs == code[digit])
        {
            digit++;
            if(code.Length == digit)
            {
                ArrowDownAnimation.SetBool("Sink", true);
                ArrowLeftAnimation.SetBool("Sink", true);
                ArrowUpAnimation.SetBool("Sink", true);
                ArrowRightAnimation.SetBool("Sink", true);
                clock.increaseLvl();
            }
        }
        else
        {
            digit = 0;
        }
    }
}
