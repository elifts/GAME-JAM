using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;

public class timer : MonoBehaviour
{
    public int level;
    public float rotation;
    public float maxrot;
    public float intcrease;
    public GameObject[] lighton;
    public Animator winner;

    public ParticleSystem[] water;
    public AudioSource[] WaterAudio;
    public GameObject[] WaterCollider;

    public AudioSource sound1;
    public AudioSource sound2;
    public AudioSource sound3;

    public float bangchance;
    public int bangchance2;

    public AudioSource main;
    public AudioClip[] mainaudios;

    public int goodluckme;
    public bool audioplayingfor11;

    public Material mat1;
    public Material mat2;
    public Material mat3;
    public Material mat4;
    public Material mat5;
    public Material mat6;
    public Material mat7;

    public AudioSource err;

    private void Awake()
    {
        bangchance = maxrot - rotation;
        float t = Mathf.InverseLerp(0, 244, bangchance);
        float mappedValue = Mathf.Lerp(120, 0, t);
        bangchance2 = (int)mappedValue;
        StartCoroutine(noise());
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        mat1.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        mat2.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        mat3.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        mat4.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        mat5.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        mat6.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        mat7.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
        StartCoroutine(flash(mat1, 1));
    }

    void Update()
    {
        rotation -= 0.004f;

        rotation = Mathf.Clamp(rotation, -35f, maxrot);

        transform.localRotation = Quaternion.Euler(0, 0, rotation);

        maxrot = intcrease * level - 35;
        if (level >= 11)
        {
            maxrot = float.PositiveInfinity;
            rotation = rotation + 4;
            transform.localRotation = Quaternion.Euler(0, 0, rotation);
        }
        bangchance = maxrot - rotation;
        float t = Mathf.InverseLerp(0, 180, bangchance);
        float mappedValue = Mathf.Lerp(100, 0, t);
        bangchance2 = (int)mappedValue;
        if (level == 11)
        {
            bangchance2 = 10;
        }

        float ts = Mathf.InverseLerp(-35, 244, rotation);
        float mappedValues = Mathf.Lerp(0, 10, ts);
        goodluckme = (int)mappedValues;
        if (!main.isPlaying)
        {
            if (audioplayingfor11)
            {
                err.Play();
                StartCoroutine(enadjwd());
            }
            main.clip = mainaudios[goodluckme];
            main.Play();
            if(goodluckme >= 10)
            {
                audioplayingfor11 = true;
            }
        }
    }
    IEnumerator enadjwd()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void increaseLvl()
    {
        level++;
        lightons();
        if(level == 10)
        {
            winner.SetBool("open", true);
        }
        
        if (level == 3)
        {
            mat1.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.207843137255f, 0, 0) * 3.48854f);
            StartCoroutine(flash(mat2, 3));
        }
        else if (level == 5)
        {
            mat2.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.207843137255f, 0, 0) * 3.48854f);
            StartCoroutine(flash(mat3, 5));
        }
        else if (level == 7)
        {
            mat3.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.207843137255f, 0, 0) * 3.48854f);
            StartCoroutine(flash(mat4, 7));
        }
        else if (level == 8)
        {
            mat4.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.207843137255f, 0, 0) * 3.48854f);
            StartCoroutine(flash(mat5, 9));
            StartCoroutine(flash(mat6, 9));
        }
        else if (level == 9)
        {
            StartCoroutine(flash(mat5, 9));
            StartCoroutine(flash(mat6, 9));
        }
        else if (level == 10)
        {
            mat6.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.207843137255f, 0, 0) * 3.48854f);
            mat5.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.207843137255f, 0, 0) * 3.48854f);
        }
    }
    IEnumerator flash(Material mat, int levels)
    {
        while(level == levels)
        {
            mat.SetColor("_EmissionColor", new Vector4(0, 0, 0, 0));
            yield return new WaitForSeconds(1);
            mat.SetColor("_EmissionColor", new Vector4(0.7490196078f, 0.207843137255f, 0, 0) * 3.48854f);
            yield return new WaitForSeconds(1);
        }
       
        
        
    }
    public void lightons()
    {
        if(level > 10)
        {
            return;
        }
        for(int i = 0; i < level + 1; i++)
        {
            lighton[i].SetActive(true);
        }
    }

    public void max()
    {
        rotation += 27f;

        rotation = Mathf.Clamp(rotation, -12.5f, maxrot);

        transform.localRotation = Quaternion.Euler(0, 0, rotation);
    }

    public void lvlup()
    {
        level++;
        maxrot =+ 18;
    }
    IEnumerator noise()
    {
        while (true)
        {

            int ran = Random.Range(1, bangchance2);
            yield return new WaitForSeconds(1f);
            if (ran == 1)
            {
                ran = Random.Range(1, 4);
                if(ran == 1)
                {
                    sound1.Play();
                }
                else if (ran == 2)
                {
                    sound2.Play();
                }
                else
                {
                    sound3.Play();
                }
                water[ran - 1].Play();
                WaterCollider[ran - 1].SetActive(true);
                WaterAudio[ran - 1].Play();
            }
        }
    }
    
}