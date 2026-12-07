using UnityEngine;

[CreateAssetMenu(fileName = "GuestData", menuName = "ScriptableObjects/GuestData")]
public class GuestData : ScriptableObject {
    public string characterName;
    public RegionData region;
    public WeaponData weapon;
    public WorkData work;
    public TextAsset dialogue;
    public string invitationExpDate;
    public string workLicense;
    public Sprite photo;
    public string weaponCertificate;

    public TextAsset crystalFailText;
    public bool shouldAllowIn = true;
}
