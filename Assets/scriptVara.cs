using UnityEngine;

public class scriptVara : MonoBehaviour
{
    [Tooltip("Velocidade horizontal do NPC. O sinal (+ ou -) define o lado inicial.")]
    public float speed = 2f;

    [Header("Evitar queda na borda da plataforma (opcional)")]
    public bool evitarQueda = true;
    public Transform groundCheck;
    public LayerMask groundlayer;
    public float groundCheckDistance = 0.3f;

    [Header("Detecção de pulo na cabeça")]
    [Tooltip("Quanto mais perto de 1, mais 'de cima' o contato precisa ser para contar como pulo na cabeça.")]
    [Range(0f, 1f)]
    public float sensibilidadePuloNaCabeca = 0.5f;

    private bool facing = true; // true = olhando para a direita

    void Update()
    {
        // (Opcional) Vira antes de sair da plataforma, para o NPC não cair da borda.
        if (evitarQueda && groundCheck != null)
        {
            bool temChaoNaFrente = Physics2D.Linecast(groundCheck.position, groundCheck.position + Vector3.down * groundCheckDistance, groundlayer);
            if (!temChaoNaFrente)
            {
                InverterDirecao();
            }
        }

        // O NPC anda sempre para o mesmo lado até que algo o faça inverter.
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        if (speed > 0 && !facing) InverterVisual();
        else if (speed < 0 && facing) InverterVisual();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        scriptWoody jogador = collision.gameObject.GetComponent<scriptWoody>();

        if (jogador != null)
        {
            // Descobre se o Woody bateu por cima do NPC (pulo na cabeça) ou de frente.
            ContactPoint2D contato = collision.GetContact(0);
            bool pulouNaCabeca = Vector2.Dot(contato.normal, Vector2.up) > sensibilidadePuloNaCabeca;

            if (pulouNaCabeca)
            {
                // NPC destruído ao ser pisado.
                Destroy(gameObject);
            }
            else
            {
                // Colisão de frente: aciona a tela de Game Over.
                jogador.Morrer();
            }
        }
        else
        {
            // Só inverte se o contato foi pelo LADO (parede/obstáculo).
            // Isso evita inverter a direção só por pousar em cima do piso.
            ContactPoint2D contato = collision.GetContact(0);
            bool contatoLateral = Mathf.Abs(contato.normal.x) > 0.5f;

            if (contatoLateral)
            {
                InverterDirecao();
            }
        }
    }

    void InverterDirecao()
    {
        speed *= -1;
    }

    void InverterVisual()
    {
        facing = !facing;
        Vector3 escala = transform.localScale;
        escala.x *= -1;
        transform.localScale = escala;
    }
}
