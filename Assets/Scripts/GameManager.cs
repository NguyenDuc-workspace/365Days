using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI REFERENCES")]
    public Image backgroundImage;
    public Transform actionGrid;
    public GameObject actionButtonPrefab;
    public StockPopupController stockPopup;

    public TextMeshProUGUI txt_CareerInfo;
    public TextMeshProUGUI txt_Conditions;
    public TextMeshProUGUI txt_Message;
    public TextMeshProUGUI txt_EfficiencyMain;
    public TextMeshProUGUI txt_MoodWillDetail;

    [Header("GAME DATA")]
    public LocationData currentLocation;

    [Header("PLAYER VITALS")]
    public int maxStamina = 100;
    public int currentStamina = 100;
    public int hunger = 0;
    public int health = 100;

    [Header("MENTAL STATS")]
    public int stress = 0;
    public int mood = 100;
    public int will = 100;

    [Header("CAREER & ECONOMY")]
    public int money = 10000000;
    public int intelligence = 0;
    public int weeklyKPI = 0;
    public int jobLevel = 1;

    [Header("DEBTS & EVENTS")]
    public bool isMomSick = true;
    public bool tuitionDebt = false;

    [Header("TIME SYSTEM")]
    public int currentDay = 1;
    public int timeSlot = 0;
    public int actionsDone = 0;

    void Awake() { if (Instance == null) Instance = this; else Destroy(gameObject); }

    void Start()
    {
        if (currentLocation != null) GoToLocation(currentLocation);
        UpdateUI();
        ShowMessage("Game Start!");
    }

    public void GoToLocation(LocationData newLocation)
    {
        currentLocation = newLocation;
        UpdateBackgroundByTime();
        RefreshActionButtons();
        ShowMessage("Moved to: " + newLocation.locationName);
        UpdateUI();
    }

    void UpdateBackgroundByTime()
    {
        if (currentLocation != null && currentLocation.backgrounds.Length > 0)
        {
            int index = Mathf.Clamp(timeSlot, 0, currentLocation.backgrounds.Length - 1);
            if (currentLocation.backgrounds[index] != null)
                backgroundImage.sprite = currentLocation.backgrounds[index];
        }
    }

    void RefreshActionButtons()
    {
        foreach (Transform child in actionGrid) Destroy(child.gameObject);

        if (currentLocation != null)
        {
            foreach (ActionData action in currentLocation.availableActions)
            {
                if (action.requiredLocation != null && action.requiredLocation != currentLocation) continue;
                DayOfWeek today = (DayOfWeek)(currentDay % 7);
                if (action.allowedDays.Count > 0 && !action.allowedDays.Contains(today)) continue;
                TimeSlot currentEnum = (TimeSlot)timeSlot;
                if (action.allowedTimeSlots.Count > 0 && !action.allowedTimeSlots.Contains(currentEnum)) continue;
                if (jobLevel < action.requiredJobLevel) continue;

                GameObject btnObj = Instantiate(actionButtonPrefab, actionGrid);
                ActionButton btnScript = btnObj.GetComponent<ActionButton>();
                if (btnScript != null) btnScript.SetupButton(action, this);

                TextMeshProUGUI btnText = btnObj.GetComponentInChildren<TextMeshProUGUI>();
                if (btnText != null) btnText.text = action.actionName;
            }
        }
    }

    // --- LOGIC HÀNH ĐỘNG CHÍNH ---
    public void PerformAction(ActionData action)
    {
        if (action.staminaCost > 0 && currentStamina < action.staminaCost)
        {
            ShowMessage("Quá mệt, cần nghỉ ngơi!");
            return;
        }

        if (action.isStockMarket)
        {
            if (stockPopup != null)
            {
                stockPopup.OpenPopup(action, money);
                return;
            }
        }

        if (action.moneyCost > 0 && money < action.moneyCost)
        {
            ShowMessage("Không đủ tiền!");
            return;
        }

        FinalizeAction(action, action.moneyCost);
    }

    // --- LOGIC CHỨNG KHOÁN (DEBUG MẠNH) ---
    public void PerformStockTrade(ActionData action, int investAmount)
    {
        Debug.Log($"---> STOCK TRADE GỌI THÀNH CÔNG! Số tiền đầu tư: {investAmount}");

        // Random từ 0.0 đến 100.0
        float roll = UnityEngine.Random.Range(0f, 100f);
        float multiplier = 0f;
        string resultText = "";

        if (roll < 40f) // 0 - 40 (40%)
        {
            multiplier = -0.5f; // Lỗ 50%
            resultText = "<color=red>LỖ CẮT LỖ (-50%)</color>";
        }
        else if (roll < 80f) // 40 - 80 (40%)
        {
            multiplier = 0.2f; // Lãi 20%
            resultText = "<color=green>LÃI NHẸ (+20%)</color>";
        }
        else if (roll < 95f) // 80 - 95 (15%)
        {
            multiplier = 0.5f; // Lãi 50%
            resultText = "<color=green>LÃI KHÁ (+50%)</color>";
        }
        else if (roll < 99.9f) // 95 - 99.9 (4.9%)
        {
            multiplier = 1.0f; // Lãi 100%
            resultText = "<color=yellow>LÃI ĐẬM (+100%)</color>";
        }
        else // 99.9 - 100 (0.1%)
        {
            multiplier = 10.0f; // Lãi 1000%
            resultText = "<color=purple>JACKPOT!!! (x10)</color>";
        }

        int profitOrLoss = Mathf.RoundToInt(investAmount * multiplier);

        Debug.Log($"Stock Roll: {roll:F2}% | Profit: {profitOrLoss}");
        ShowMessage($"{resultText}\nBiến động: {profitOrLoss:N0}");

        // Gọi FinalizeAction với cost là SỐ ÂM của profit (để hàm trừ đi số âm -> thành cộng tiền)
        FinalizeAction(action, -profitOrLoss);
    }

    void FinalizeAction(ActionData action, int customMoneyCost)
    {
        float efficiency = CalculateEfficiency();
        int actualKPI = Mathf.RoundToInt(action.kpiGain * efficiency);

        currentStamina -= action.staminaCost;
        hunger += action.hungerCost;

        // --- XỬ LÝ TIỀN CHÍNH XÁC ---
        int oldMoney = money;

        // Tiền = Tiền cũ - Chi phí + Thu nhập từ hành động
        money = money - customMoneyCost + action.moneyGain;

        Debug.Log($"TIỀN THAY ĐỔI: {oldMoney:N0} -> {money:N0} (Cost: {customMoneyCost:N0})");

        weeklyKPI += actualKPI;
        stress += action.stressChange;
        mood += action.moodChange;
        will += action.willChange;
        health += action.healthChange;
        intelligence += action.intelligenceGain;

        ClampStats();

        actionsDone += action.actionPointCost;
        CheckNextTimeSlot();
        UpdateUI();
    }

    float CalculateEfficiency()
    {
        float baseValue = (mood + will) / 2.0f;
        return (baseValue + 30f) / 100f;
    }

    void CheckNextTimeSlot()
    {
        if (actionsDone >= 2)
        {
            actionsDone = 0;
            timeSlot++;
            if (timeSlot > 3) EndDayLogic();
            UpdateBackgroundByTime();
            RefreshActionButtons();
        }
    }

    void EndDayLogic()
    {
        timeSlot = 0;
        if (currentDay % 7 == 0) CheckWeeklyKPI();
        CheckDebts();
        int penalty = (hunger / 2) + (stress / 2);
        maxStamina = Mathf.Max(20, 100 - penalty);
        currentStamina = maxStamina;
        currentDay++;
        ShowMessage($"New Day! Max Stamina: {maxStamina}");
    }

    void CheckWeeklyKPI()
    {
        int target = jobLevel * 50;
        if (weeklyKPI >= target) { jobLevel++; money += 500; ShowMessage("PROMOTION!"); }
        else if (weeklyKPI < target / 2) { jobLevel = 1; money -= 200; ShowMessage("DEMOTION!"); }
        weeklyKPI = 0;
    }

    void CheckDebts()
    {
        if (isMomSick) { will -= 10; mood -= 5; }
        if (currentDay % 30 == 0 && money < 1000) tuitionDebt = true;
        if (tuitionDebt) will -= 15;
    }

    void ClampStats()
    {
        hunger = Mathf.Clamp(hunger, 0, 100);
        stress = Mathf.Clamp(stress, 0, 100);
        mood = Mathf.Clamp(mood, 0, 100);
        will = Mathf.Clamp(will, 0, 100);
        health = Mathf.Clamp(health, 0, 100);
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }

    public void ShowMessage(string msg) { if (txt_Message != null) txt_Message.text = msg; }

    void UpdateUI()
    {
        if (txt_CareerInfo)
        {
            string[] periods = { "Morning", "Noon", "Afternoon", "Night" };
            string period = (timeSlot < 4) ? periods[timeSlot] : "Night";
            txt_CareerInfo.text = $"Day {currentDay} ({period})\nMoney: ${money:N0}\nKPI: {weeklyKPI} (Lv {jobLevel})";
        }
        if (txt_Conditions) txt_Conditions.text = $"Stamina: {currentStamina}/{maxStamina}\nHunger: {hunger}%\nHealth: {health}\nStress: {stress}%";
        float eff = CalculateEfficiency() * 100;
        if (txt_EfficiencyMain)
        {
            txt_EfficiencyMain.text = $"EFF: {eff:F0}%";
            txt_EfficiencyMain.color = eff >= 100 ? Color.green : (eff >= 50 ? Color.yellow : Color.red);
        }
        if (txt_MoodWillDetail) txt_MoodWillDetail.text = $"Mood: {mood}\nWill: {will}\n(Base + 30%)";
    }
}