using UnityEngine;

[RequireComponent(typeof(PlayerAnimation))]
public class NpcMover : MonoBehaviour
{
    private const string TagTaquara = "Taquara";

    [Header("Destinos específicos")]
    [SerializeField] private Transform[] destinos;

    [Range(0f, 1f)]
    [SerializeField] private float chanceDeIrParaDestino = 0.5f;

    [Header("Taquaras")]
    [Range(0f, 1f)]
    [SerializeField] private float chanceDeIrParaTaquara = 0.3f;

    [Header("Velocidade de movimento")]
    [Min(0.01f)]
    [SerializeField] private float velocidade = 1.5f;

    [Header("Distância que pode andar")]
    [Min(0.5f)]
    [SerializeField] private float distanciaMaxima = 4f;

    [Header("Tempo andando")]
    [Min(0f)]
    [SerializeField] private float tempoMinimoAndando = 1f;

    [Min(0f)]
    [SerializeField] private float tempoMaximoAndando = 3f;

    [Header("Tempo parado")]
    [Min(0f)]
    [SerializeField] private float tempoMinimoParado = 1f;

    [Min(0f)]
    [SerializeField] private float tempoMaximoParado = 3f;

    private Vector3 origem;
    private Vector3 destino;
    private float tempoRestante;

    private bool estaAndando;

    private PlayerAnimation animacao;
    private GameObject[] taquaras;

    private void Awake()
    {
        animacao = GetComponent<PlayerAnimation>();
        origem = transform.position;
        AtualizarTaquaras();
    }

    private void Start()
    {
        Parar();
    }

    private void Update()
    {
        tempoRestante -= Time.deltaTime;

        if (!estaAndando)
        {
            if (tempoRestante <= 0f)
            {
                EscolherDestino();
            }

            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            destino,
            velocidade * Time.deltaTime);

        Vector3 direcao = destino - transform.position;
        animacao.Animacao(new Vector2(direcao.x, direcao.y));

        if (Vector3.SqrMagnitude(transform.position - destino) <= 0.001f ||
            tempoRestante <= 0f)
        {
            transform.position = destino;
            Parar();
        }
    }

    private void EscolherDestino()
    {
        if (Random.value < chanceDeIrParaTaquara &&
            TentarIrAteUmaTaquara())
        {
            return;
        }

        if (destinos != null &&
            destinos.Length > 0 &&
            Random.value < chanceDeIrParaDestino)
        {
            Transform destinoEscolhido = destinos[Random.Range(0, destinos.Length)];

            if (destinoEscolhido != null)
            {
                DefinirDestino(destinoEscolhido.position);
                return;
            }
        }

        Vector3 eixo = Random.value < 0.5f
            ? Vector3.right
            : Vector3.up;

        float sentido = Random.value < 0.5f ? -1f : 1f;
        float distancia = Random.Range(0.5f, distanciaMaxima);

        DefinirDestino(origem + eixo * sentido * distancia);
    }

    private bool TentarIrAteUmaTaquara()
    {
        RemoverTaquarasInvalidas();

        if (taquaras == null || taquaras.Length == 0)
        {
            AtualizarTaquaras();
        }

        RemoverTaquarasInvalidas();

        if (taquaras == null || taquaras.Length == 0)
        {
            return false;
        }

        GameObject taquaraEscolhida =
            taquaras[Random.Range(0, taquaras.Length)];

        if (taquaraEscolhida == null)
        {
            return false;
        }

        DefinirDestino(taquaraEscolhida.transform.position);
        return true;
    }

    private void AtualizarTaquaras()
    {
        taquaras = GameObject.FindGameObjectsWithTag(TagTaquara);
    }

    private void RemoverTaquarasInvalidas()
    {
        if (taquaras == null)
        {
            return;
        }

        int quantidadeValidas = 0;

        for (int i = 0; i < taquaras.Length; i++)
        {
            if (taquaras[i] != null)
            {
                taquaras[quantidadeValidas] = taquaras[i];
                quantidadeValidas++;
            }
        }

        if (quantidadeValidas == taquaras.Length)
        {
            return;
        }

        if (quantidadeValidas == 0)
        {
            taquaras = null;
            return;
        }

        GameObject[] taquarasValidas = new GameObject[quantidadeValidas];

        for (int i = 0; i < quantidadeValidas; i++)
        {
            taquarasValidas[i] = taquaras[i];
        }

        taquaras = taquarasValidas;
    }

    private void DefinirDestino(Vector3 novoDestino)
    {
        destino = novoDestino;

        float distancia = Vector3.Distance(transform.position, destino);
        float tempoNecessario = distancia / velocidade;

        float tempoAleatorio = Random.Range(
            tempoMinimoAndando,
            tempoMaximoAndando);

        tempoRestante = Mathf.Max(tempoAleatorio, tempoNecessario);
        estaAndando = true;

        Vector3 direcao = destino - transform.position;
        animacao.Animacao(new Vector2(direcao.x, direcao.y));
    }

    private void Parar()
    {
        estaAndando = false;
        tempoRestante = Random.Range(
            tempoMinimoParado,
            tempoMaximoParado);

        animacao.Animacao(Vector2.zero);
    }
}
