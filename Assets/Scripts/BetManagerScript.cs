using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
public class BetManagerScript : MonoBehaviour
{
    public TMP_Text betsText;
    public Button oneBtn;
    public Button fiveBtn;
    public Button tenBtn;
    public Button twentyBtn;
    public Button fiftyBtn;
    public Button hundredBtn;
    public Button thousandBtn;
    public PlayerScript playerScript;
    public PlayerScript dealerScript;
    public int currentBet = 0;
    public int totalbet = 0;
    
    public event Action OnAnyBetButtonClicked;
    
    // Call back function for GameMangerScript to enable and disable tutorial text
    private void NotifyBetClicked()
    {
        OnAnyBetButtonClicked?.Invoke();
    }

    public void chipButtonClicked(int  chipValue)
    {
        NotifyBetClicked();
        int applied = ApplyBet(chipValue);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    
    private int ApplyBet(int requestedAmount)
    {
        int playerCredit = playerScript.GetPlayerMoney();
        int dealerCredit = dealerScript.GetPlayerMoney();

        // Player contributes
        int playerActualBet = Mathf.Min(requestedAmount, playerCredit);
        if (playerActualBet > 0)
        {
            playerScript.AdjustMoneyPlayer(-playerActualBet);
            totalbet += playerActualBet;
        }

        // Dealer contributes
        int dealerActualBet = Mathf.Min(requestedAmount, dealerCredit);
        if (dealerActualBet > 0)
        {
            dealerScript.AdjustMoneyPlayer(-dealerActualBet);
            totalbet += dealerActualBet;
        }

        return playerActualBet;
    }
}

