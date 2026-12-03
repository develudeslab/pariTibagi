using System.Collections;
using System.Collections;
using UnityEngine;

/// <summary>
/// Faz o objeto seguir a posição do toque usando Rigidbody2D.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class SeguidorDeAlvoRigidbody2D : MonoBehaviour
{
    [Header("Configurações de Movimento")]

    [SerializeField]
    [Tooltip("Velocidade com que o objeto se move até o destino.")]
    private float velocidade = 5f;

    [Header("Pausa ao Encostar na Taquara")]

    [SerializeField]
    [Tooltip("Tempo, em segundos, que o player ficará parado.")]
    private float tempoParadoNaTaquara = 2f;

    private Camera _cam;
    private InputHandler _input;
    private Rigidbody2D _rb;
    private PlayerAnimation _animacao;

    private Vector2 _destino;
    private bool _pressionando;
    private bool _parado;

    private Coroutine _coroutinePausa;

    private void Awake()
    {
        _cam = Camera.main;
        _input = FindFirstObjectByType<InputHandler>();
        _rb = GetComponent<Rigidbody2D>();
        _animacao = GetComponent<PlayerAnimation>();

        _destino = _rb.position;
    }

    private void OnEnable()
    {
        InputHandler.OnContatoIniciado += AoIniciarContato;
        InputHandler.OnContatoFinalizado += AoFinalizarContato;
    }

    private void OnDisable()
    {
        InputHandler.OnContatoIniciado -= AoIniciarContato;
        InputHandler.OnContatoFinalizado -= AoFinalizarContato;
    }

    private void AoIniciarContato()
    {
        _pressionando = true;
    }

    private void AoFinalizarContato()
    {
        _pressionando = false;
    }

    private void Update()
    {
        if (_pressionando && !_parado && _input != null && _cam != null)
        {
            Vector2 posicaoTela = _input.PosicaoInput;

            Vector3 posicaoMundo = _cam.ScreenToWorldPoint(
                new Vector3(posicaoTela.x, posicaoTela.y, 0f)
            );

            _destino = new Vector2(posicaoMundo.x, posicaoMundo.y);
        }
    }

    private void FixedUpdate()
    {
        if (_parado)
        {
            _animacao?.Animacao(Vector2.zero);
            return;
        }

        Vector2 direcao = _destino - _rb.position;

        _animacao?.Animacao(direcao.normalized);

        Vector2 novaPosicao = Vector2.MoveTowards(
            _rb.position,
            _destino,
            velocidade * Time.fixedDeltaTime
        );

        _rb.MovePosition(novaPosicao);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Taquara"))
        {
            IniciarPausa();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Rio"))
        {
            velocidade = 3f;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Rio"))
        {
            velocidade = 7f;
        }
    }

    private void IniciarPausa()
    {
        if (_coroutinePausa != null)
        {
            StopCoroutine(_coroutinePausa);
        }

        _coroutinePausa = StartCoroutine(PausarMovimento());
    }

    private IEnumerator PausarMovimento()
    {
        _parado = true;
        _rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(tempoParadoNaTaquara);

        _parado = false;
        _coroutinePausa = null;
    }
}