using System.Collections;
using UnityEngine;

public class InimigoMovement : MonoBehaviour
{
    private Vector2 positionTarget;
    [SerializeField] private float limitesLaterais, speedMoveMin, speedMoveMax, amplitudeY;

    private float inicioY, speedMove = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inicioY = transform.position.y;

        positionTarget = new Vector2(limitesLaterais, transform.position.y);
        StartCoroutine(Movimentar());
    }

    private IEnumerator Movimentar()
    {
        while (true)
        {
            transform.position = Vector2.MoveTowards(transform.position, positionTarget, speedMove * Time.deltaTime);

            float y = inicioY + Mathf.Sin(Time.time * speedMove) * amplitudeY;
            transform.position = new Vector2(transform.position.x, y);

            if (Vector2.Distance(transform.position, positionTarget) < 0.05f) 
            {
                limitesLaterais *= -1;
                positionTarget = new Vector2(limitesLaterais, inicioY);
                speedMove = Random.Range(speedMoveMin, speedMoveMax);
            }

            yield return null;
        }
    }
}
