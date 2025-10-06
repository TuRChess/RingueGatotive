using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.PlayerSettings;

public class SwipeManager : MonoBehaviour
{
    public EsquivarAtaque esquivar;
    private Vector3 pontoInicial;
    public float speedReturn;
    [SerializeField] private float limitRange, forcaDesviar, tempoAntesDeVoltar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SceneManager.LoadSceneAsync("GameUI", LoadSceneMode.Additive);
        Time.timeScale = 1f; // retoma o tempo normal
        if (esquivar)
        {
            esquivar.OnSwipeReleased += OnScreenReleased;
        }
        pontoInicial = esquivar.transform.position;
    }

    private void Update()
    {
        LimitSwipe();
    }

    void OnScreenReleased(SwipeDirection directionSwipe)
    {
        if (directionSwipe == SwipeDirection.None) return; // solto em x==0 não conta
        HandleDecision(directionSwipe);
    }


    void HandleDecision(SwipeDirection directionSwipe)
    {
        if (directionSwipe == SwipeDirection.Right)
        {  
            StartCoroutine(MoveToStartPosition(esquivar.transform, speedReturn));
            ReiniciarEsquiva();
        }
        else if (directionSwipe == SwipeDirection.Left)
        {
            StartCoroutine(MoveToStartPosition(esquivar.transform, speedReturn));
            ReiniciarEsquiva();
        }
        else if (directionSwipe == SwipeDirection.Up)
        {
            StartCoroutine(MoveToStartPosition(esquivar.transform, speedReturn));
            ReiniciarEsquiva();
        }
        else if (directionSwipe == SwipeDirection.Down)
        {
            StartCoroutine(MoveToStartPosition(esquivar.transform, speedReturn));
            ReiniciarEsquiva();
        }

        if (esquivar)
        {
            esquivar.OnSwipeReleased -= OnScreenReleased;
        }
    }

    void ReiniciarEsquiva()
    {
        if (esquivar)
        {
            esquivar.OnSwipeReleased += OnScreenReleased;
        }
    }

    public void LimitSwipe()
    {
        Vector3 esquivarPosition = esquivar.transform.position;

        if (esquivarPosition.x > limitRange)
        {
            esquivar.canSwipe = false;
            float distancia = Mathf.Min(esquivarPosition.x + forcaDesviar, limitRange + forcaDesviar);
            esquivar.transform.position = new Vector2(distancia, esquivarPosition.y);
            StartCoroutine(MoveToStartPosition(esquivar.transform, speedReturn));
        }
        else if (esquivarPosition.x < -limitRange)
        {
            esquivar.canSwipe = false;
            float distancia = Mathf.Max(esquivarPosition.x - forcaDesviar, -limitRange - forcaDesviar);
            esquivar.transform.position = new Vector2(distancia, esquivarPosition.y);
            StartCoroutine(MoveToStartPosition(esquivar.transform, speedReturn));
        }
    }

    IEnumerator MoveToStartPosition(Transform pontoFinalDoDeslize, float speed)
    {
        esquivar.canSwipe = false;
        esquivar.canAttack = false;

        yield return new WaitForSeconds(tempoAntesDeVoltar);
        Vector3 finalPosition = pontoFinalDoDeslize.position;
        esquivar.AbrirOuFecharPatas(false);
        float speedRetornar = 0f;

        while (speedRetornar < 1f)
        {
            speedRetornar += Time.deltaTime * speed;
            pontoFinalDoDeslize.position = Vector3.Lerp(finalPosition, pontoInicial, speedRetornar);
            yield return null;
        }

        if (Vector3.Distance(pontoFinalDoDeslize.position, pontoInicial) < 0.05f)
        {
            esquivar.canSwipe = true;
            esquivar.canAttack = true;
        }
    }
}
