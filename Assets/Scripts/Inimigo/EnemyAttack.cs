using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private GameObject atencaoIcon;
    private float tempoDeReaparecimento;
    [SerializeField] private float tempoMinimoReaparecerAtaque, tempoMaximoReaparecerAtaque;
    private Vector2 posicaoAparecer;

    [SerializeField] private GameObject attackIcon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(AparecerAtencaoIcon());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator AparecerAtencaoIcon()
    {
        while (true) {
            tempoDeReaparecimento = UnityEngine.Random.Range(tempoMinimoReaparecerAtaque, tempoMaximoReaparecerAtaque);

            if (UnityEngine.Random.Range(0, 2) == 0)
                posicaoAparecer = new Vector2(5f, 0f);
            else
                posicaoAparecer = new Vector2(-5f, 0f);

            GameObject alerta = Instantiate(atencaoIcon, posicaoAparecer, Quaternion.identity);

            yield return new WaitUntil(() => alerta == null);

            StartCoroutine(Atacar(posicaoAparecer.x));
        }
    }

    IEnumerator Atacar(float posicaoAtaque)
    {
        GameObject ataque = null;
        if (posicaoAtaque > 0f)
        {
            posicaoAparecer = new Vector2(5f, 0f);
            ataque = Instantiate(attackIcon, posicaoAparecer, Quaternion.identity);

            Vector3 scaleIcon = new Vector2(-ataque.transform.localScale.x, ataque.transform.localScale.y);
            ataque.transform.localScale = scaleIcon;
        }
        else if (posicaoAtaque < 0f)
        {
            posicaoAparecer = new Vector2(-5f, 0f);
            ataque = Instantiate(attackIcon, posicaoAparecer, Quaternion.identity);
        }

        yield return new WaitUntil(() => ataque == null);

        yield return new WaitForSeconds(tempoDeReaparecimento);
    }
}
