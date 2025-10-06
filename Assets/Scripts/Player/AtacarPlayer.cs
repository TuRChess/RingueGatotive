using System.Collections;
using UnityEngine;

public class AtacarPlayer : MonoBehaviour
{
    public int activeFingerId = -1;
    public float screenZ;
    public Camera cam;

    public EsquivarAtaque esquivar;

    [SerializeField] float tempoAntesDeVoltar, velocidadeSoco, limiteAltura;
    [SerializeField] private int dano;
    [SerializeField] private GameObject arranhao;
    [SerializeField] private float tempoArranharAtivo;

    Vector2 distanciaSoco, posicaoInicialDaPata;

    [SerializeField] private AudioSource audios;
    [SerializeField] private AudioClip socos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audios = GetComponent<AudioSource>();

        cam = Camera.main;
        posicaoInicialDaPata = transform.position;
        distanciaSoco = new Vector2(posicaoInicialDaPata.x, limiteAltura);
    }

    // Update is called once per frame
    void Update()
    {
        if (!esquivar.canSwipe && !esquivar.canAttack) return;
        if (Input.touchCount == 0) return; // se não tiver toque nenhum retorna

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i); // Pega a entrada do toque e atribui a uma variável

            // Início do Toque na tela
            if ((touch.phase == TouchPhase.Began && activeFingerId == -1) && TouchHitsThis(touch.position))
            {
                activeFingerId = touch.fingerId; // Pega o dedo ativo na tela e passa a identificação da ordem que foi tocado

                Vector3 worldAtFinger = ScreenToWorld(touch.position);
            }

            //Final do toque, dedo retirado da tela = objeto no ponto final
            if (touch.fingerId == activeFingerId && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
            {
                audios.PlayOneShot(socos);
                StartCoroutine(Ataque(velocidadeSoco));

                activeFingerId = -1;
            }
        }
    }

    IEnumerator Ataque(float speed)
    {
        esquivar.canAttack = false;
        esquivar.canSwipe = false;
        SpriteRenderer render = GetComponent<SpriteRenderer>();
        render.sprite = esquivar.pataAberta;

        float speedRetornar = 0f;

        while (speedRetornar < 1f)
        {
            speedRetornar += Time.deltaTime * speed;
            transform.position = Vector2.Lerp(transform.position, distanciaSoco, Mathf.SmoothStep(0, 1, speedRetornar));
            yield return null;
        }

        yield return new WaitForSeconds(tempoAntesDeVoltar);
        render.sprite = esquivar.pataFechada;

        speedRetornar = 0f;

        while (speedRetornar < 1f)
        {
            speedRetornar += Time.deltaTime * speed;
            transform.position = Vector2.Lerp(distanciaSoco, posicaoInicialDaPata, Mathf.SmoothStep(0, 1, speedRetornar));
            yield return null;
        }

        Vector2 posicaoAtualDaPata = transform.position;
        if (Vector2.Distance(posicaoAtualDaPata, posicaoInicialDaPata) < 0.05f)
        {
            esquivar.canAttack = true;
            esquivar.canAttack = true;
        }
        
    }

    Vector3 ScreenToWorld(Vector2 screenPos)
    {
        //Converte considerando a profundidade do objeto (serve para 2D e 3D)
        var screenPosition = new Vector3(screenPos.x, screenPos.y, screenZ);
        return cam.ScreenToWorldPoint(screenPosition);
    }

    bool TouchHitsThis(Vector2 screenPos)
    {
        Vector3 world = ScreenToWorld(screenPos);
        Collider2D col = Physics2D.OverlapPoint(world);
        return col != null && col == GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            VidaInimigo inimigo = collision.gameObject.GetComponent<VidaInimigo>();
            if (inimigo != null && !esquivar.canSwipe)
            {
                inimigo.MachucarInimigo(dano);
                GameObject arranhaoObj = Instantiate(arranhao, transform.position + new Vector3(0f, 5f, 0f), Quaternion.identity);
                StartCoroutine(DestruirHitMark(arranhaoObj, tempoArranharAtivo));
            }
        }
    }

    IEnumerator DestruirHitMark(GameObject item, float tempoAtivo)
    {
        yield return new WaitForSeconds(tempoAtivo);
        Destroy(item);
    }
}
