using UnityEngine;

public class timer : MonoBehaviour
{
    public int level;
    public float rotation;
    public float maxrot;

    void Update()
    {
        rotation -= 0.002f;

        rotation = Mathf.Clamp(rotation, -35f, maxrot);

        transform.localRotation = Quaternion.Euler(0, 0, rotation);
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