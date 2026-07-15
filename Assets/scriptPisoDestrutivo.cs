using UnityEngine;

// Anexe este script em qualquer objeto de piso/plataforma que deve
// destruir o jogador ao ser tocado (a "piso_destrutivo").
//
// O que ele faz automaticamente, sem precisar mexer no Inspector:
// 1. Pega TODOS os Collider2D presentes no objeto e marca "Is Trigger = true".
// 2. Quando o Woody (jogador) tocar em qualquer um desses colliders, ele é destruído.
//
// Como usar:
// - Selecione o(s) objeto(s) de piso destrutivo na Hierarchy (pode selecionar
//   vários de uma vez).
// - Add Component > scriptPisoDestrutivo.
// - (Opcional) Atribua a layer "piso_destrutivo" a eles, se quiser usá-la
//   para outras verificações (ex: raycasts de outros scripts).
public class scriptPisoDestrutivo : MonoBehaviour
{
    void Awake()
    {
        // Garante que todo collider deste objeto vire trigger,
        // mesmo que alguém esqueça de marcar o "Is Trigger" no Inspector.
        Collider2D[] colisores = GetComponents<Collider2D>();
        foreach (Collider2D col in colisores)
        {
            col.isTrigger = true;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Identifica o jogador pelo próprio script do Woody, em vez de
        // depender da tag (no projeto o objeto "woody" está como Untagged).
        scriptWoody jogador = other.GetComponent<scriptWoody>();
        if (jogador != null)
        {
            jogador.Morrer(); // aciona a tela de Game Over
        }
    }
}
