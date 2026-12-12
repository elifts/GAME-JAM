using UnityEngine;

public class text : MonoBehaviour
{
    public int tecxtselected;
    public GameObject[] texts;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < 4; i++)
            texts[i].SetActive(false);
        texts[tecxtselected].SetActive(true);
    }
}
