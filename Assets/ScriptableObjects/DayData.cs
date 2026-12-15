using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDay", menuName = "ScriptableObjects/Day")]
public class DayData : ScriptableObject
{
    // TODO: anything else per day? do we need to interleave some kind of events with the guests?
    public string dayName;
    public string date;
    public TextAsset scrolldata;
    public TextAsset rulebookdata;
    public List<GuestData> arrivingGuests;
    public string eveningImageObjName;
}