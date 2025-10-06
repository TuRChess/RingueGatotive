using UnityEngine;
using UnityEngine.UI;

public class TelaDeDano : MonoBehaviour
{
    private Image painelImage;
    [SerializeField] private Sprite[] spritesDano;
    [SerializeField] private int index;
    private VidaGatotive vidaGatotive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        index = 0;
        painelImage = GetComponent<Image>();
        vidaGatotive = FindFirstObjectByType<VidaGatotive>();

        Color alpha = new Color(painelImage.color.r, painelImage.color.g, painelImage.color.b, 0f);
        painelImage.color = alpha;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MudarTela()
    {
        if(index < spritesDano.Length)
        {
            painelImage.sprite = spritesDano[index];
            index++;
        }
        
    }
}
