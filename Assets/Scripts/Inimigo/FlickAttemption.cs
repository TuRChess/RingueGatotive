using System.Collections;
using UnityEngine;

public class FlickAttemption : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    [SerializeField] private float timeLapse, tempoMaximoParaEsquivar, tempoMinimoParaEsquivar, tempoAtivoFinal;
    private float tempoParaEsquivar;
    private bool enemyCanAttack = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        tempoParaEsquivar = Random.Range(tempoMinimoParaEsquivar, tempoMaximoParaEsquivar);

        StartCoroutine(Piscar());
        StartCoroutine(TempoDeEsquiva());
    }

    IEnumerator Piscar()
    {
        while (!enemyCanAttack) 
        {
            if (spriteRenderer.color.a == 0f)
            {
                spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);   
            }
            else
            {
                spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0f);
            }

            yield return new WaitForSeconds(timeLapse);
            timeLapse = Mathf.Lerp(timeLapse, 0.01f, 0.2f);
        }

        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);
        yield return new WaitForSeconds(tempoAtivoFinal);

        Destroy(this.gameObject);
    }

    IEnumerator TempoDeEsquiva()
    {
        yield return new WaitForSeconds(tempoParaEsquivar);
        enemyCanAttack = true;
    }
}
