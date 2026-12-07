using UnityEngine;

[CreateAssetMenu(fileName = "GuestData", menuName = "ScriptableObjects/GuestData")]
public class GuestData : ScriptableObject {
    public string characterName;
    public RegionData region;
    public WeaponData weapon;
    public WorkData work;
    public InvitationData invitation;
    public LicenseData workLicense;
    public Sprite photo;
    public VerificationData weaponCertificate;
    public bool shouldAllowIn = true;
}
