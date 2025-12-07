using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StockPopupController : MonoBehaviour
{
    [Header("UI REFERENCES")]
    public GameObject panelRoot; 
    public Button[] investmentButtons; 
    public TextMeshProUGUI[] buttonLabels; 

    private int[] investmentAmounts = { 1000000, 2000000, 5000000, 10000000, 15000000 };

    private ActionData currentAction; 

    void Start()
    {
        panelRoot.SetActive(false);

        for (int i = 0; i < investmentButtons.Length; i++)
        {
            int amount = investmentAmounts[i];
 
            if (i < buttonLabels.Length)
                buttonLabels[i].text = "$" + (amount / 1000000) + "M";

            
            investmentButtons[i].onClick.AddListener(() => OnSelectAmount(amount));
        }
    }

    
    public void OpenPopup(ActionData action, int currentMoney)
    {
        currentAction = action;
        panelRoot.SetActive(true);

        
        for (int i = 0; i < investmentButtons.Length; i++)
        {
            if (currentMoney >= investmentAmounts[i])
            {
                investmentButtons[i].interactable = true;
            }
            else
            {
                investmentButtons[i].interactable = false; 
            }
        }
    }

    public void ClosePopup()
    {
        panelRoot.SetActive(false);
    }

    
    void OnSelectAmount(int amount)
    {
       
        GameManager.Instance.PerformStockTrade(currentAction, amount);
        ClosePopup();
    }
}