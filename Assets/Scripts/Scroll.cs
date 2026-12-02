using UnityEngine;
using TMPro;
using UnityEngine.UI;



public class Scroll : MonoBehaviour

{
    public TextAsset scrollText;
    public TMP_Text textMeshPro;
    public ScrollRect scrollRect;


    void Start()
    {
        textMeshPro.text = scrollText.text;
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 1f;
    }
    
    public void ScrollToBottom()
    {
        var scrollRect = GetComponent<ScrollRect>();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    void Update()
    {
        
    }
}
