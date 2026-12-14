using UnityEngine;
using UnityEngine.UI;

public class QuickPhotoChanger : MonoBehaviour
{
    public Sprite[] guestPhotos; // Drag all your guest Sprites directly here
    private int index = 0;

    // Call this whenever a new person arrives!
    public void NextPhoto()
    {
        if (guestPhotos.Length == 0) return;

        index = (index + 1) % guestPhotos.Length;
        GetComponent<Image>().sprite = guestPhotos[index];
    }
}
