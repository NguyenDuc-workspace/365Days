using UnityEngine;

public class TooltipController : MonoBehaviour
{
    public GameObject detailPanel; 

    void Start()
    {
        
        if (detailPanel != null)
            detailPanel.SetActive(false);
    }

    
    public void ToggleTooltip()
    {
        if (detailPanel != null)
        {
            
            bool isActive = detailPanel.activeSelf;
            detailPanel.SetActive(!isActive);
        }
    }
}