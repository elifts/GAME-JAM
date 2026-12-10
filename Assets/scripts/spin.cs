using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class spin : MonoBehaviour
{
    public float[] correctangle;
    public bool AmIAtTheCorrectAngleOrNot;
    public float fukdis;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int randomInt = Random.Range(0, 4);
        this.transform.Rotate(new Vector3(0,0, randomInt*90));
        foreach (float angle in correctangle)
        {

            fukdis = this.transform.rotation.eulerAngles.z;
            if (this.transform.rotation.eulerAngles.z < angle + 20 && this.transform.rotation.eulerAngles.z > angle - 20)
            {
                AmIAtTheCorrectAngleOrNot = true;
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void click(GameObject hit)
    {
        if (hit == this.gameObject)
        {
            transform.Rotate(0, 0, 90);
            AmIAtTheCorrectAngleOrNot = false;
            foreach (float angle in correctangle)
            {
                
                fukdis = this.transform.rotation.eulerAngles.z;
                if (this.transform.rotation.eulerAngles.z < angle + 20 && this.transform.rotation.eulerAngles.z > angle - 20)
                {
                    AmIAtTheCorrectAngleOrNot = true;
                }
                
            }
           
        }
    }
}