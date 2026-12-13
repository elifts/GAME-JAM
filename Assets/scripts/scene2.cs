using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using USD.NET;

public class scene2 : MonoBehaviour
{
    public bool a2;
    public float fog;
    public GameObject water;
    public Material mats;
    public AudioSource audios;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(a());
    }

    // Update is called once per frame
    void Update()
    {
        if (a2)
        {
            fog = Mathf.Pow(2, Time.timeSinceLevelLoad - 20);
            RenderSettings.fogDensity = fog;
            
            if (Time.timeSinceLevelLoad > 17 && Time.timeSinceLevelLoad < 17.1f)
            {
                water.GetComponent<Renderer>().material = mats;
                audios.Play();

            }
            if (Time.timeSinceLevelLoad > 20)
            {
                SceneManager.LoadScene(1);
            }
        }
    }
    IEnumerator a()
    {
        
        yield return new WaitForSeconds(10f);
        if (!a2)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else
        {
            yield return new WaitForSeconds(10f);
            SceneManager.LoadScene(1);
        }
        

    }
}
