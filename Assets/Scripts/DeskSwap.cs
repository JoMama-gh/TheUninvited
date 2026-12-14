using UnityEngine;
using UnityEngine.UI;

public class DeskSwap : MonoBehaviour
{
    public GameObject openedVersion; // Drag RulebookOpen here
    [Range(0.1f, 0.9f)]
    public float screenSplitPercent = 0.42f; // 0.42 = right where your left counter meets the right desk

    private Image closedImage;

    void Awake() => closedImage = GetComponent<Image>();

    void Update()
    {
        bool onRightDesk = transform.position.x > (Screen.width * screenSplitPercent);

        openedVersion.transform.position = transform.position;
        openedVersion.SetActive(onRightDesk);
        closedImage.enabled = !onRightDesk;
    }
}
