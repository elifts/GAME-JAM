using UnityEngine;

public class timer : MonoBehaviour
{
    public int level;
    public float rotation;
    public float maxrot;
    public float intcrease;
    public GameObject[] lighton;

    public Animator winner;


    void Update()
    {
        rotation -= 0.002f;

        rotation = Mathf.Clamp(rotation, -35f, maxrot);

        transform.localRotation = Quaternion.Euler(0, 0, rotation);

        maxrot = intcrease * level - 35;

        
    }

    public void increaseLvl()
    {
        level++;
        lightons();
        if(level == 10)
        {
            winner.SetBool("open", true);
        }
    }

    public void lightons()
    {
        for(int i = 0; i < level + 1; i++)
        {
            lighton[i].SetActive(true);
        }
    }

    public void max()
    {
        rotation += 9f;

        rotation = Mathf.Clamp(rotation, -12.5f, maxrot);

        transform.localRotation = Quaternion.Euler(0, 0, rotation);
    }

    public void lvlup()
    {
        level++;
        maxrot =+ 18;
    }

    
}