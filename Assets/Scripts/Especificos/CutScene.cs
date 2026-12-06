using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CutScene : MonoBehaviour
{
    [Header("Imagens da garota")]
    [SerializeField] private Sprite[] imagensGarota;

    [Header("Imagens do garoto")]
    [SerializeField] private Sprite[] imagensGaroto;

    [Header("Índices das garotas")]
    [SerializeField] private int[] indicesGarotas = { 1, 3 };

    [Header("Índices dos garotos")]
    [SerializeField] private int[] indicesGarotos = { 0, 2 };

    [Header("Referências")]
    [SerializeField] private Image imagemExibida;
    [SerializeField] private TextoCut textoCut;

    [Header("Configurações")]
    [Min(0.1f)]
    [SerializeField] private float tempoPorImagem = 4f;

    [Min(0f)]
    [SerializeField] private float duracaoFade = 0.3f;

    [Header("Cena ao terminar")]
    [SerializeField] private string proximaCena;

    private Sprite[] imagensAtuais;
    private CanvasGroup canvasGroup;
    private bool avancarImagem;

    private void Awake()
    {
        if (imagemExibida != null)
        {
            canvasGroup = imagemExibida.GetComponent<CanvasGroup>();
        }

        SelecionarImagensDoPersonagem();
    }

    private void Start()
    {
        if (imagemExibida == null ||
            imagensAtuais == null ||
            imagensAtuais.Length == 0)
        {
            Debug.LogWarning(
                "As imagens da cutscene não foram configuradas para o personagem selecionado.");

            CarregarProximaCena();
            return;
        }

        StartCoroutine(ExecutarCutscene());
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0) &&
            !Input.GetKeyDown(KeyCode.Space) &&
            !Input.GetKeyDown(KeyCode.Return))
        {
            return;
        }

        if (textoCut != null &&
            textoCut.CompletarTextoAtual())
        {
            return;
        }

        avancarImagem = true;
    }

    private void SelecionarImagensDoPersonagem()
    {
        int indiceSelecionado =
            PlayerPrefs.GetInt(Personagens.ChaveSelecao, indicesGarotas[0]);

        if (indiceSelecionado == indicesGarotos[0] || indiceSelecionado == indicesGarotos[1])
        {
            imagensAtuais = imagensGaroto;
        }
        else
        {
            imagensAtuais = imagensGarota;
        }
    }

    private IEnumerator ExecutarCutscene()
    {
        for (int indice = 0; indice < imagensAtuais.Length; indice++)
        {
            if (imagensAtuais[indice] == null)
            {
                continue;
            }

            imagemExibida.sprite = imagensAtuais[indice];
            imagemExibida.enabled = true;
            avancarImagem = false;

            if (textoCut != null)
            {
                textoCut.MostrarTexto(indice);
            }

            yield return Fade(0f, 1f);

            float tempo = 0f;

            while (tempo < tempoPorImagem && !avancarImagem)
            {
                tempo += Time.deltaTime;
                yield return null;
            }

            yield return Fade(1f, 0f);
        }

        imagemExibida.enabled = false;

        if (textoCut != null)
        {
            textoCut.LimparTexto();
        }

        CarregarProximaCena();
    }

    private IEnumerator Fade(float alphaInicial, float alphaFinal)
    {
        if (canvasGroup == null || duracaoFade <= 0f)
        {
            yield break;
        }

        float tempo = 0f;
        canvasGroup.alpha = alphaInicial;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                alphaInicial,
                alphaFinal,
                tempo / duracaoFade);

            yield return null;
        }

        canvasGroup.alpha = alphaFinal;
    }

    private void CarregarProximaCena()
    {
        if (!string.IsNullOrWhiteSpace(proximaCena))
        {
            SceneManager.LoadScene(proximaCena);
        }
    }
}
