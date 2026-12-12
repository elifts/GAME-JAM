using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using static UnityEngine.Rendering.DebugUI.Table;

public class text : MonoBehaviour
{
    public int tecxtselected;
    public GameObject[] texts;
    public GameObject cursor;
    public Vector3 rot;
    public Vector3 offset;
    public LayerMask maskss;
    public TextMeshPro textMeshPro;
    public GameObject alert;
    public ending end;
    public PlayableDirector endcutscene;
    public bool aaaaaa;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (end.clickAT.IsPressed())
        {
            Physics.Raycast(cursor.transform.position + offset, rot, out RaycastHit HitInfo, 100);
            Debug.DrawRay(cursor.transform.position + offset, rot, new Color(1, 0, 0), 100);
            for (int i = 0; i < 4; i++)
            {

                if (HitInfo.collider.gameObject.name[..^1] == "Doc ")
                {
                    texts[i].SetActive(false);
                    tecxtselected = HitInfo.collider.gameObject.name[^1] - '0' - 1;
                    Debug.Log(tecxtselected);
                    texts[tecxtselected].SetActive(true);


                }
            }
            Debug.Log(HitInfo.collider.gameObject.name);
            if (HitInfo.collider.gameObject.name[..^1] == "Doc " || HitInfo.collider.gameObject == null)
            {

            }
            else if (HitInfo.collider.gameObject.name == "close")
            {
                alert.SetActive(false);
            }
            else if (HitInfo.collider.gameObject.name == "THE END" && !aaaaaa)
            {
                endcutscene.Play();
                aaaaaa = true;
            }
            else
            {
                alert.SetActive(true);
                textMeshPro.text = "The exception unknown software exception 0xe000000" + HitInfo.collider.gameObject.name[^1] + " occured in the application at C/Program Files/" + HitInfo.collider.gameObject.name[..^1];
            }
        }
        
    }
}
