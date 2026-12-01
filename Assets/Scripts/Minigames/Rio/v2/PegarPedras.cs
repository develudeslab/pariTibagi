using UnityEngine;

public class PegarPedras : MonoBehaviour
{
    public bool CarregandoPedra = false;
    public GameObject Com;
    public GameObject Sem;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(CarregandoPedra) return;
        if (other.CompareTag("Pedra") && !CarregandoPedra)
        {
            Destroy(other.gameObject);
            CarregandoPedra = true;
        }
    }

    void Update()
    {
        if (!CarregandoPedra)
        {
            Com.SetActive(false);
            Sem.SetActive(true);
            return;
        }
        if(CarregandoPedra)
        {
            Debug.Log("Carregando pedra");
            Com.SetActive(true);
            Sem.SetActive(false);
        }
    }

}
