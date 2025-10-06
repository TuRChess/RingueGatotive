using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VidaInimigo : MonoBehaviour
{
    [SerializeField] private Sprite[] spriteDano;
    private SpriteRenderer spriteRenderer;
    private int index = 0;

    [SerializeField] private Image painelVitoria;

    [SerializeField] private float vidaMax;
    private float vidaAtual;

    [SerializeField] private AudioSource audios;
    [SerializeField] private AudioClip latido;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audios = GetComponent<AudioSource>();

        vidaAtual = vidaMax;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void MachucarInimigo(int dano)
    {
        vidaAtual--;

        audios.PlayOneShot(latido);

        if (vidaAtual <= 0)
        {
            if (painelVitoria == null)
            {
                painelVitoria = GameObject.Find("TelaVitoria")?.GetComponent<Image>();
            }
            Color alpha = new Color(painelVitoria.color.r, painelVitoria.color.g, painelVitoria.color.b, 1f);
            painelVitoria.color = alpha;

            Time.timeScale = 0f; // pausa o tempo
        }
        else if (vidaAtual <= vidaMax - 2 && vidaAtual > 1)
        {
            spriteRenderer.sprite = spriteDano[index+1];
        }
        else if (vidaAtual <= vidaMax - 4)
        {
            spriteRenderer.sprite = spriteDano[index+2];
        }
    }
}
