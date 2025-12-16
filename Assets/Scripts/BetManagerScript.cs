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
    
    public event Action OnAnyBetButtonClicked;

    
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
    
    private void NotifyBetClicked()
    {
        OnAnyBetButtonClicked?.Invoke();
    }

    private void betminiClicked()
    {
        int applied = ApplyBet(1);
        currentBet = 1;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void oneBtnClicked()
    {
        NotifyBetClicked();
        int applied = ApplyBet(1);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void fiveBtnClicked()
    {
        NotifyBetClicked();
        int applied = ApplyBet(5);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void tenBtnClicked()
    {
        NotifyBetClicked();
        int applied = ApplyBet(10);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void twentyBtnClicked()
    {
        NotifyBetClicked();
        int applied = ApplyBet(20);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void fiftyBtnClicked()
    {
        NotifyBetClicked();
        int applied = ApplyBet(50);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void hundredBtnClicked()
    {
        NotifyBetClicked();
        int applied = ApplyBet(100);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void thousandBtnClicked()
    {
        NotifyBetClicked();
        int applied = ApplyBet(1000);
        currentBet += applied;
        betsText.text =  "Bet : £: " +currentBet.ToString();
    }
    private void betmaxClicked()
    {
        int applied = ApplyBet(int.MaxValue);
        currentBet += applied;
        Debug.Log("Applied" + applied.ToString());
        betsText.text =  "Bet : £: " +currentBet.ToString();
        Debug.Log("Current bet " + currentBet.ToString());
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
    
    // Update is called once per frame
    void Update()
    {
        
    }
}

