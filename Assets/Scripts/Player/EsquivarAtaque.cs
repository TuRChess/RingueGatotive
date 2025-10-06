using UnityEngine;
using UnityEngine.EventSystems;

public enum SwipeDirection { None, Up, Down, Left, Right}

public class EsquivarAtaque : MonoBehaviour
{
    public bool keepOffset = true;
    public Camera cam;
    public int activeFingerId = -1;
    public float screenZ;
    public Vector3 dragOffset;

    public bool canSwipe = true;
    public bool canAttack = true;

    public Sprite pataAberta, pataFechada;
    [SerializeField] private SpriteRenderer pataEsquerda, pataDireita;

    public System.Action<SwipeDirection> OnSwipeReleased; //Evento de quando o dedo desencostar da tela

    private void Awake()
    {
        cam = Camera.main;
    }

    private void OnEnable()
    {
        // Salva a profundidade atual do objeto para converter Screen->World corretamente
        screenZ = cam.WorldToScreenPoint(transform.position).z;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount == 0 && activeFingerId != -1)
        {
            activeFingerId = -1;
            AbrirOuFecharPatas(false);
        }

        if (!canSwipe && !canAttack) return;
        if (Input.touchCount == 0) return; // se não tiver toque nenhum retorna

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i); // Pega a entrada do toque e atribui a uma variável
            AbrirOuFecharPatas(true);
            // Início do Deslizar na tela
            if ((touch.phase == TouchPhase.Began && activeFingerId == -1) && TouchHitsThis(touch.position))
            {
                activeFingerId = touch.fingerId; // Pega o dedo ativo na tela e passa a identificação da ordem que foi tocado

                Vector3 worldAtFinger = ScreenToWorld(touch.position);
                dragOffset = keepOffset ? (transform.position - worldAtFinger) : Vector3.zero;
            }

            // Arrastar ou Deslizar em si
            if (touch.fingerId == activeFingerId && touch.phase == TouchPhase.Moved)
            {
                Vector3 worldAtFinger = ScreenToWorld(touch.position);
                transform.position = worldAtFinger + dragOffset;
            }

            //Final do deslize, dedo retirado da tela = objeto no ponto final
            if (touch.fingerId == activeFingerId && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
            {
                AbrirOuFecharPatas(false);
                //Emite o evento de onde foi solto
                SwipeDirection directionSwipe = transform.position.x > 0f ? SwipeDirection.Right :
                    transform.position.x < 0f ? SwipeDirection.Left :
                    transform.position.y > 0f ? SwipeDirection.Up :
                    transform.position.y < 0f ? SwipeDirection.Down :
                    SwipeDirection.None;

                OnSwipeReleased?.Invoke(directionSwipe); // avisa o Swipe Manager

                activeFingerId = -1;
            }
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

    public void AbrirOuFecharPatas(bool prepararGarras)
    {
        if (prepararGarras) {
            pataEsquerda.sprite = pataAberta;
            pataDireita.sprite = pataAberta;
        }
        else {
            pataEsquerda.sprite = pataFechada;
            pataDireita.sprite = pataFechada;
        }
    }
}
