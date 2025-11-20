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
    public Button betMinimumBtn;
    public Button betMaximumBtn;
    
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        betMinimumBtn.onClick.AddListener(() => betminiClicked());
        betMaximumBtn.onClick.AddListener(() => betmaxClicked());
        oneBtn.onClick.AddListener(() => oneBtnClicked());
        fiveBtn.onClick.AddListener(() => fiveBtnClicked());
        tenBtn.onClick.AddListener(() => tenBtnClicked());
        twentyBtn.onClick.AddListener(() => twentyBtnClicked());
        fiftyBtn.onClick.AddListener(() => fiftyBtnClicked());
        hundredBtn.onClick.AddListener(() => hundredBtnClicked());
        thousandBtn.onClick.AddListener(() => thousandBtnClicked());
    }

    private void betminiClicked()
    {
        int applied = ApplyBet(1);
        currentBet = applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void oneBtnClicked()
    {
        int applied = ApplyBet(1);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void fiveBtnClicked()
    {
        int applied = ApplyBet(5);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void tenBtnClicked()
    {
        int applied = ApplyBet(10);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void twentyBtnClicked()
    {
        int applied = ApplyBet(20);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void fiftyBtnClicked()
    {
        int applied = ApplyBet(50);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void hundredBtnClicked()
    {
        int applied = ApplyBet(100);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void thousandBtnClicked()
    {
        int applied = ApplyBet(1000);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void betmaxClicked()
    {
        int applied = ApplyBet(playerScript.GetPlayerMoney());
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    
    private int ApplyBet(int requestedAmount)
    {
        int playerCredit = playerScript.GetPlayerMoney();
        int dealerCredit = dealerScript.GetPlayerMoney();
        if (playerCredit <= 0)
            return 0;

        int playeractualBet = Mathf.Min(requestedAmount, playerCredit);
        playerScript.AdjustMoneyPlayer(-playeractualBet);
        totalbet += playeractualBet;
        
        if (dealerCredit <= 0)
            return 0;

        int dealeractualBet = Mathf.Min(requestedAmount, dealerCredit);
        dealerScript.AdjustMoneyPlayer(-dealeractualBet); 
        totalbet += dealeractualBet;

        return playeractualBet;
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}

