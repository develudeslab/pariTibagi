// PlayerAnimation.cs
using UnityEngine;

// Garante que o GameObject tenha os componentes necessários.
[RequireComponent(typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;

    private int moveXHash;
    private int moveYHash;
    private int isMovingHash;
    private int aguaHash;
    private int cortandoHash;

    private Vector2 ultimaDirecao = Vector2.zero;
    private bool estaCortando;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        moveXHash = Animator.StringToHash("MoveX");
        moveYHash = Animator.StringToHash("MoveY");
        isMovingHash = Animator.StringToHash("IsMoving");
        aguaHash = Animator.StringToHash("agua");
        cortandoHash = Animator.StringToHash("Cortando");

        ultimaDirecao = new Vector2(
            animator.GetFloat(moveXHash),
            animator.GetFloat(moveYHash)
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Rio"))
        {
            animator.SetBool(aguaHash, true);
        }

        if (CompareTag("Player") && collision.CompareTag("Taquara"))
        {
            estaCortando = true;
            animator.SetBool(cortandoHash, true);
            animator.SetBool(isMovingHash, false);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Rio"))
        {
            animator.SetBool(aguaHash, false);
        }

        if (CompareTag("Player") && collision.CompareTag("Taquara"))
        {
            estaCortando = false;
            animator.SetBool(cortandoHash, false);
        }
    }

    public void Animacao(Vector2 moveInput)
    {
        if (estaCortando)
        {
            animator.SetBool(isMovingHash, false);
            return;
        }

        bool estaMovendo = moveInput.sqrMagnitude > 0.01f;

        if (estaMovendo)
        {
            ultimaDirecao = moveInput.normalized;
        }

        animator.SetFloat(moveXHash, ultimaDirecao.x);
        animator.SetFloat(moveYHash, ultimaDirecao.y);
        animator.SetBool(isMovingHash, estaMovendo);
    }
}
