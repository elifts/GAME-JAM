using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using UnityEngine.Video;

public class ending : MonoBehaviour
{
    public float RotateSpeed;
    public InputActionAsset InputActions;
    private InputAction M_LookAction;
    public Vector2 M_Look;
    public VideoPlayer video;
    public GameObject viddeo;
    public Material effects;
    public GameObject cursorclick;
    public InputAction clickAT;
    public text aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void Awake()
    {
        M_LookAction = InputSystem.actions.FindAction("Look");
        clickAT = InputSystem.actions.FindAction("Attack");

        M_LookAction.Enable();
        clickAT.Enable();


        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        
        effects.SetFloat("_DitherSpread", 0f);
        effects.SetFloat("_ColourResolution", 99999f);
        UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        if (urpAsset != null)
        {
            urpAsset.renderScale = 1f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        M_Look = M_LookAction.ReadValue<Vector2>();
        this.transform.position = this.transform.position + new Vector3(-M_Look.x * RotateSpeed, M_Look.y * RotateSpeed, 0);
        float aaa = Mathf.Clamp(this.transform.position.x, 23.8f, 32.3f);
        float aaaa = Mathf.Clamp(this.transform.position.y, -3.45f, 3.07f);
        this.transform.position = new Vector3(aaa, aaaa, this.transform.position.z);
        if (clickAT.IsPressed())
        {
            cursorclick.SetActive(true);
        }
        else
        {
            cursorclick.SetActive(false);
        }
        if (aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa.aaaaaa)
        {
            StartCoroutine(endss());
            aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa.aaaaaa = false;
        }
    }
    IEnumerator endss()
    {
        yield return new WaitForSeconds(49.5f);
        
        video.Play();
        yield return new WaitForSeconds(2f);
        viddeo.transform.rotation = Quaternion.Euler(0, 179.939f, 0);
        yield return new WaitForSeconds(5f);
        Application.Quit();
    }
}
