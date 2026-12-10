using UnityEngine;

public class spinmaniager : MonoBehaviour
{
    public GameObject[] spinssssarray;
    private spin[] spinarray;
    public float correnctangleadd;
    public GameObject deleteTheObjectThing;
    public int correct;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spinarray = new spin[spinssssarray.Length];

        for (int i = 0; i < spinssssarray.Length; i++)
        {
            spinarray[i] = spinssssarray[i].GetComponent<spin>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        correct = 0;
        foreach (spin spin in spinarray)
        {
            if (spin.AmIAtTheCorrectAngleOrNot)
            {
                correct++;
            }
            
        }
        if(correct == 22)
        {
            Destroy(deleteTheObjectThing);
        }
    }

    public void OnClick(GameObject hit)
    {
        foreach (spin spin in spinarray)
        {
            spin.click(hit);
        }
    }
}
