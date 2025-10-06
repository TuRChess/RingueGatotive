using System.Collections;
using UnityEngine;

public class AttackCollision : MonoBehaviour
{
    [SerializeField] private float tempoParaDestruir;
    [SerializeField] private int danoParaDar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(EsperarParaDestruir());
    }

    IEnumerator EsperarParaDestruir()
    {
        yield return new WaitForSeconds(tempoParaDestruir);
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<VidaGatotive>().MachucarJogador(danoParaDar);
            Debug.Log("Dano");
        }
    }
}
