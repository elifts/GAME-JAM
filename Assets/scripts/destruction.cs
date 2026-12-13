using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class destruction : MonoBehaviour
{
    public ParticleSystem[] pipe;
    public ParticleSystem[] water;
    public AudioSource[] PipeAudio;
    public AudioSource[] WaterAudio;
    public GameObject[] PipeCollider;
    public GameObject[] WaterCollider;
    public Material effects;
    public int randomsss;
    public int randomss;
    public int randoms;
    public GameObject waterss;
    public float speed;
    public float fillspeed;
    public float slowlevel;
    public float maxslowlevel;
    public timer sctiptforlvl;
    public int level;
    public float change;
    public int fixdtchange;
    public float waterlvl;
    public float death;
    public Scene deathsce;
    public AudioSource error;
    public bool aaaaaa;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        level = sctiptforlvl.level;
        change = 20f - 0.0001f * Mathf.Pow(level, 5);
        fixdtchange = ((int)change);
        effects.SetFloat("_DitherSpread", 0.1f);
        effects.SetFloat("_ColourResolution", 8f);
        UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        if (urpAsset != null)
        {
            urpAsset.renderScale = .2f;
        }
        StartCoroutine(destructions());

    }

    // Update is called once per frame
    void Update()
    {
        level = sctiptforlvl.level;
        speed = 0;
        for (int i = 0; i < 4; i++)
        {
            if (water[i].isPlaying)
            {
                speed = speed + fillspeed * 1.5f;
            }
        }
        if (waterss.transform.position.y > waterlvl)
        {
            speed = speed - fillspeed / 2;
        }
        waterss.transform.position = new Vector3(0, speed, 0) + waterss.transform.position;
        if (waterss.transform.position.y > death-.05f)
        {
            error.Play();
        }
        if (waterss.transform.position.y > death)
        {
            SceneManager.LoadScene(4);
        }
        
        
        if(level > 10 && !aaaaaa)
        {
            fillspeed = fillspeed / 8;
            aaaaaa = true;


        }
        change = 20f - 0.0001f * Mathf.Pow(level, 5);
        fixdtchange = ((int)change);
    }

    IEnumerator destructions()
    {
        while (true)
        {
            randoms = Random.Range(1, fixdtchange);
            randomss = Random.Range(0, 3);
            randomsss = Random.Range(0, 4);

            yield return new WaitForSeconds(1);
            if(randoms == 1)
            {
                if (randomss == 0 && !pipe[randomsss].isPlaying || randomss == 1 && !pipe[randomsss].isPlaying)
                {
                    pipe[randomsss].Play();
                    PipeAudio[randomsss].Play();
                    PipeCollider[randomsss].SetActive(true);
                }
                else
                {
                    if (!water[randomsss].isPlaying)
                    {
                        water[randomsss].Play();
                        WaterCollider[randomsss].SetActive(true);
                        WaterAudio[randomsss].Play();
                    }

                }
            }
            
        }
    }
}
