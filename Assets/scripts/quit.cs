using UnityEngine;
using UnityEngine.InputSystem;

public class quit : MonoBehaviour
{
    public InputAction quits;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        quits = InputSystem.actions.FindAction("Quit");
    }

    // Update is called once per frame
    void Update()
    {
        if (quits.IsPressed())
        {
            Application.Quit();
        }
    }
}
