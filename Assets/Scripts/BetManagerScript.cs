using TMPro;
using System;
using UnityEngine;

public class BetManagerScript : MonoBehaviour
{
    public TMP_Text betsText;
    public PlayerScript playerScript;
    public PlayerScript dealerScript;
    public int currentBet;
    public int totalbet;
    
    public event Action OnAnyBetButtonClicked;
    
    // Call back function for GameMangerScript to enable and disable tutorial text
    private void NotifyBetClicked()
    {
        OnAnyBetButtonClicked?.Invoke();
    }

    public void ChipButtonClicked(int  chipValue)
    {
        NotifyBetClicked();
        int applied = ApplyBet(chipValue);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    
    private int ApplyBet(int requestedAmount)
    {
        int playerCredit = playerScript.GetMoney();
        int dealerCredit = dealerScript.GetMoney();

        // Player contributes
        int playerActualBet = Mathf.Min(requestedAmount, playerCredit);
        if (playerActualBet > 0)
        {
            playerScript.AdjustMoney(-playerActualBet);
            totalbet += playerActualBet;
        }

        // Dealer contributes
        int dealerActualBet = Mathf.Min(requestedAmount, dealerCredit);
        if (dealerActualBet > 0)
        {
            dealerScript.AdjustMoney(-dealerActualBet);
            totalbet += dealerActualBet;
        }

        return playerActualBet;
    }
}

