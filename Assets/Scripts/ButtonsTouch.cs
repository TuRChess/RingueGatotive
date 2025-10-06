using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonsTouch : MonoBehaviour
{
    public int activeFingerId = -1;
    private float screenZ;
    public Camera cam;

    public string nomeDaCena;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount == 0) return; // se não tiver toque nenhum retorna

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i); // Pega a entrada do toque e atribui a uma variável

            // Início do Toque na tela
            if ((touch.phase == TouchPhase.Began && activeFingerId == -1) && TouchHitsThis(touch.position))
            {
                activeFingerId = touch.fingerId; // Pega o dedo ativo na tela e passa a identificação da ordem que foi tocado
                CarregarCena();
            }

            //Final do toque, dedo retirado da tela = objeto no ponto final
            if (touch.fingerId == activeFingerId && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
            {
                activeFingerId = -1;
            }
        }
    }

    void CarregarCena()
    {
        if(!string.IsNullOrEmpty(nomeDaCena))
            SceneManager.LoadScene(nomeDaCena);
    }

    bool TouchHitsThis(Vector2 screenPos)
    {
        screenZ = cam.WorldToScreenPoint(transform.position).z;
        Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, screenZ));

        int layerMask = 1 << LayerMask.NameToLayer("BotaoJogo");
        Collider2D col = Physics2D.OverlapPoint(world, layerMask);

        return col != null && col == GetComponent<Collider2D>();
    }
}
