using System.Collections;
using TMPro;
using UnityEngine;

public class TextoCut : MonoBehaviour
{
    [Header("Texto")]
    [SerializeField] private TMP_Text texto;

    [TextArea(3, 10)]
    [SerializeField] private string[] textos;

    [Header("Configurações")]
    [Min(0f)]
    [SerializeField] private float atrasoEntreLetras = 0.05f;

    private Coroutine coroutineDigitacao;
    private int indiceTextoAtual = -1;

    private void Awake()
    {
        if (texto == null)
        {
            texto = GetComponent<TMP_Text>();
        }

        if (texto != null)
        {
            texto.text = string.Empty;
        }
    }

    public void MostrarTexto(int indice)
    {
        if (texto == null ||
            textos == null ||
            indice < 0 ||
            indice >= textos.Length)
        {
            return;
        }

        if (coroutineDigitacao != null)
        {
            StopCoroutine(coroutineDigitacao);
        }

        indiceTextoAtual = indice;
        coroutineDigitacao = StartCoroutine(DigitarTexto(textos[indice]));
    }

    public bool CompletarTextoAtual()
    {
        if (coroutineDigitacao == null || texto == null)
        {
            return false;
        }

        StopCoroutine(coroutineDigitacao);

        texto.ForceMeshUpdate();
        texto.maxVisibleCharacters = texto.textInfo.characterCount;

        coroutineDigitacao = null;
        return true;
    }

    public void LimparTexto()
    {
        if (coroutineDigitacao != null)
        {
            StopCoroutine(coroutineDigitacao);
            coroutineDigitacao = null;
        }

        indiceTextoAtual = -1;

        if (texto != null)
        {
            texto.text = string.Empty;
        }
    }

    private IEnumerator DigitarTexto(string textoAtual)
    {
        if (string.IsNullOrWhiteSpace(textoAtual))
        {
            texto.text = string.Empty;
            coroutineDigitacao = null;
            yield break;
        }

        texto.text = textoAtual;
        texto.maxVisibleCharacters = 0;
        texto.ForceMeshUpdate();

        int quantidadeCaracteres = texto.textInfo.characterCount;

        for (int quantidade = 1;
             quantidade <= quantidadeCaracteres;
             quantidade++)
        {
            texto.maxVisibleCharacters = quantidade;

            yield return new WaitForSeconds(atrasoEntreLetras);
        }

        texto.maxVisibleCharacters = quantidadeCaracteres;
        coroutineDigitacao = null;
    }
}
