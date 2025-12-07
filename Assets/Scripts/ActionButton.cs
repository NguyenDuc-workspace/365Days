using UnityEngine;
using TMPro; 

public class ActionButton : MonoBehaviour
{
    private ActionData actionData;
    private GameManager gameManager;

    
    public void SetupButton(ActionData data, GameManager manager)
    {
        this.actionData = data;      
        this.gameManager = manager;  
    }

    public void OnClick()
    {
        if (gameManager != null && actionData != null)
        {
            gameManager.PerformAction(actionData);
        }
    }
}