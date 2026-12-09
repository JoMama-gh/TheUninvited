using UnityEngine;

[CreateAssetMenu(fileName = "VerificationData", menuName = "ScriptableObjects/VerificationData")]
public class VerificationData : ScriptableObject {
    public string personName;
    public WeaponData weapon;
    public Sprite picture;
}
