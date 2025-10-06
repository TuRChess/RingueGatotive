using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AtivarBotoes : MonoBehaviour
{
    Image tela;
    [SerializeField] private TextMeshProUGUI textTela;

    private void Start()
    {
        tela = GetComponent<Image>();
    }
    // Update is called once per frame
    void Update()
    {
        if (tela.color.a <= 0f)
        {
            textTela.gameObject.SetActive(false);
        }
        else
        {
            textTela.gameObject.SetActive(true);
        }
    }
}
