using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewLocation", menuName = "Game/Location Data")]
public class LocationData : ScriptableObject
{
    public string locationName; 

    [Header("BACKGROUNDS")]
    [Tooltip("Thứ tự: 0:Morning -> 1:Noon -> 2:Afternoon -> 3:Night")]
    public Sprite[] backgrounds; 

    [Header("AVAILABLE ACTIONS")]
    
    public List<ActionData> availableActions;
}