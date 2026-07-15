using System.Diagnostics.Contracts;
using UnityEngine;

public class scriptPlataforma : MonoBehaviour
{
    private Vector2 posIni;
    public float deslocamento = 1;
    private float cont = 0;
    public float largura = 1;
    public float altura = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float x = Mathf.Sin(cont * largura);
        float y = Mathf.Cos(cont * altura);

        posIni = transform.position;

    }

    // Update is called once per frame
    void Update()
    {
        float x = Mathf.Sin(cont) * largura;
        float y = Mathf.Cos(cont) * altura;

        transform.position = new Vector2(posIni.x + x, posIni.y + y);

        cont += deslocamento * Time.deltaTime;

        if (cont > 2 * Mathf.PI)
            cont -= 2 * Mathf.PI;
    }
}
