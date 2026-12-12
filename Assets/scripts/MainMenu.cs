using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject warning;
    public AudioSource screemaudio;
    public GameObject popupss;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void popup()
    {
        popupss.SetActive(true);
    }
    public void start()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void quits()
    {
        Application.Quit();
    }
    public void warn()
    {
        warning.SetActive(false);
        screemaudio.Play();
    }
}
