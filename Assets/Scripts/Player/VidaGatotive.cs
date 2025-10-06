using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VidaGatotive : MonoBehaviour
{
    [SerializeField] Image painelDeDano, painelDerrota;

    [SerializeField] private int vidaMaxGato;
    public int vidaAtualGato;

    [SerializeField] private AudioSource audios;
    [SerializeField] private AudioClip miado;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audios = GetComponent<AudioSource>();

        vidaAtualGato = vidaMaxGato;
    }

    public void MachucarJogador(int danoParaReceber)
    {
        if (painelDeDano == null)
        {
            painelDeDano = GameObject.Find("Sangue")?.GetComponent<Image>();
        }
        Color alpha = new Color(painelDeDano.color.r, painelDeDano.color.g, painelDeDano.color.b, 1f);
        painelDeDano.color = alpha;

        TelaDeDano mudarTela = painelDeDano.GetComponent<TelaDeDano>();
        mudarTela.MudarTela(); 
        vidaAtualGato--;

        audios.PlayOneShot(miado);

        if(vidaAtualGato <= 0)
        {
            if (painelDerrota == null)
            {
                painelDerrota = GameObject.Find("TelaDerrota")?.GetComponent<Image>();
            }
            alpha = new Color(painelDerrota.color.r, painelDerrota.color.g, painelDerrota.color.b, 1f);
            painelDerrota.color = alpha;

            Time.timeScale = 0f; // pausa o tempo
        }
    }
}
