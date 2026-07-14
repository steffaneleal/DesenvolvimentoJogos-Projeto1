using UnityEngine;

public class scriptRevelarBotoes : MonoBehaviour
{
    public GameObject[] botoes;
    public float tempoEspera = 3f;

    void Start()
    {
        foreach (GameObject botao in botoes)
        {
            if (botao != null)
                botao.SetActive(false);
        }

        Invoke(nameof(Revelar), tempoEspera);
    }

    void Revelar()
    {
        foreach (GameObject botao in botoes)
        {
            if (botao != null)
                botao.SetActive(true);
        }
    }
}
