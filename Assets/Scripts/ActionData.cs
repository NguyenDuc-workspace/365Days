using UnityEngine;
using System.Collections.Generic;
using System;

public enum TimeSlot { Morning = 0, Noon = 1, Afternoon = 2, Night = 3 }

[CreateAssetMenu(fileName = "NewAction", menuName = "Game/Action Data")]
public class ActionData : ScriptableObject
{
    [Header("INFO")]
    public string actionName;
    [TextArea] public string description;

    [Header("CONDITIONS")]
    public LocationData requiredLocation;
    public List<DayOfWeek> allowedDays;
    public List<TimeSlot> allowedTimeSlots;
    public int requiredJobLevel;

    [Header("COSTS")]
    public int actionPointCost = 1;
    public int staminaCost;
    public int hungerCost;
    public int moneyCost;

    [Header("STOCK MARKET (New!)")]
    public bool isStockMarket; 
    [Header("REWARDS (Base)")]
    public int kpiGain;
    public int moneyGain;
    public int intelligenceGain;

    [Header("STATS MODIFIERS")]
    public int stressChange;
    public int moodChange;
    public int willChange;
    public int healthChange;
}