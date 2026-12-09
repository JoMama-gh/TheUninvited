using UnityEngine;

[CreateAssetMenu(fileName = "LicenseData", menuName = "ScriptableObjects/LicenseData")]
public class LicenseData : ScriptableObject {
    public string personName;
    public WorkData title;
    public Sprite picture;
    
}
