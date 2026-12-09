using UnityEngine;

public class spin : MonoBehaviour
{
    public float correctangle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int randomInt = Random.Range(0, 3);
        this.transform.Rotate(new Vector3(0,0, randomInt*90));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void click(GameObject hit)
    {
        if(hit.name == this.gameObject.name)
        {
            this.transform.Rotate(0, 0, 90);
        }
    }
}
