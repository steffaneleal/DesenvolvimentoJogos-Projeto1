using UnityEngine;

public class scriptBg : MonoBehaviour
{
    public Transform pc;
    public float velocidadeSeguir = 0.3f;
    public float limiteEsquerdo = -2f;
    public float limiteDireito = 2f;
    private Vector3 posicaoInicial;

    void Start()
    {
        posicaoInicial = transform.position;
    }

    void LateUpdate()
    {
        if (pc != null)
        {
            float x = posicaoInicial.x + (pc.position.x - posicaoInicial.x) * velocidadeSeguir;
            x = Mathf.Clamp(x, limiteEsquerdo, limiteDireito);

            transform.position = new Vector3(x, posicaoInicial.y, transform.position.z);
        }
    }
}
