using UnityEngine;

[CreateAssetMenu(fileName = "InvitationData", menuName = "ScriptableObjects/InvitationData")]
public class InvitationData : ScriptableObject {
    public string personName;
    public string expirationDate;
    public Sprite picture;
    public RegionData region;
    public WorkData title;
    public Sprite seal;
}
