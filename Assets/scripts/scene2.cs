using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using USD.NET;

public class scene2 : MonoBehaviour
{
    public 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(a());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator a()
    {
        
        yield return new WaitForSeconds(10f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

    }
}
