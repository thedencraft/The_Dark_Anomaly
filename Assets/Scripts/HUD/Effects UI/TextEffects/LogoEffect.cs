using TMPro;
using UnityEngine;

public class LogoEffect : MonoBehaviour
{
    private TextMeshProUGUI tmp;
    private RectTransform rTransform;
    [SerializeField] private float start;
    [SerializeField] private float normal;
    [SerializeField] private float speed;
    void Start()
    {
        tmp = GetComponent<TextMeshProUGUI>();
        rTransform = GetComponent<RectTransform>();
        tmp.characterSpacing = start;
        rTransform.localScale = new Vector3(0, 1, 1);
    }
    
    void FixedUpdate()
    {
        if (tmp.characterSpacing < normal)
        {
            tmp.characterSpacing += Time.fixedDeltaTime * speed;
            rTransform.localScale = new Vector3(rTransform.localScale.x < 1 ? rTransform.localScale.x+Time.deltaTime : 1, 1, 1);
        }
    }
}
