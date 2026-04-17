using UnityEngine;
using UnityEngine.InputSystem;

public class CambiaColor : MonoBehaviour
{
    public Material material;
    public float velocidad = 1.0f;

    private float r = 0.5f;
    private float g = 0.5f;
    private float b = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        /*if (Input.GetKey(KeyCode.R)) r += velocidad * Time.deltaTime;
        if (Input.GetKey(KeyCode.F)) r -= velocidad * Time.deltaTime;

        if (Input.GetKey(KeyCode.G)) g += velocidad * Time.deltaTime;
        if (Input.GetKey(KeyCode.H)) g -= velocidad * Time.deltaTime;

        if (Input.GetKey(KeyCode.B)) b += velocidad * Time.deltaTime;
        if (Input.GetKey(KeyCode.N)) b -= velocidad * Time.deltaTime;*/

        if (Keyboard.current == null) return;

        if (Keyboard.current.rKey.isPressed) r += velocidad * Time.deltaTime;
        if (Keyboard.current.fKey.isPressed) r -= velocidad * Time.deltaTime;

        if (Keyboard.current.gKey.isPressed) g += velocidad * Time.deltaTime;
        if (Keyboard.current.hKey.isPressed) g -= velocidad * Time.deltaTime;

        if (Keyboard.current.bKey.isPressed) b += velocidad * Time.deltaTime;
        if (Keyboard.current.nKey.isPressed) b -= velocidad * Time.deltaTime;

        r = Mathf.Clamp01(r);
        g = Mathf.Clamp01(g);
        b = Mathf.Clamp01(b);

        material.SetColor("_Color", new Color(r, g, b, 1.0f));
    }
}
