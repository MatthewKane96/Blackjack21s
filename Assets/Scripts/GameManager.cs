using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    // Game buttons
    public Button dealBtn;
    public Button betBtn;
    
    public Button hitBtn;
    // Remember to keep naming conventions convention or cause problems with renaming
    [FormerlySerializedAs("stayBtn")] public Button standBtn;
    
    private int standClicks = 0;
    
    //Access the Player and Dealers script
    public PlayerScript playerScript;
    public PlayerScript dealerScript;
    public BetManagerScript betManagerScript;
    // public Text to access and update - HUD
    public TMP_Text scoreText;
    public TMP_Text dealerScoreText;
    [FormerlySerializedAs("betsText")] public TMP_Text potTotalText;
    public TMP_Text betsText;
    public TMP_Text cashText;
    public TMP_Text mainText;
    public TMP_Text standBtnText;
    public TMP_Text roundText;
    public TMP_Text dealercashText;
    
    // Add Probability of next card bust variable  
    
    //  Card hiding dealer's 1st card
    public GameObject hideCard;
    // How much is bet
    int pot = 0;
    // Intialising Round 
    public int roundCounter = 1;
    // Card counter 
     int playerCardCounter = 0;
     int dealerCardCounter = 0;
    void Start()
    {
        // Add  on click listeners to the buttons and // Declutter UI upon game start  
        betBtn.onClick.AddListener(() => BetClicked());
        //cashText - betsText;
        dealBtn.onClick.AddListener(() => DealClicked());
        hitBtn.gameObject.SetActive(false);
        hitBtn.onClick.AddListener(() => HitClicked());
        standBtn.gameObject.SetActive(false);
        standBtn.onClick.AddListener(() => StandClicked());
        //Enable to hide one of the dealer's cards by overlaying image of back of card
        hideCard.gameObject.SetActive(true);
    }
        
    private void DealClicked()
    {
        // Reset round, hide text, prep for new hand
        playerScript.ResetHand();
        dealerScript.ResetHand();
        // Hide deal hand score at start of deal
        mainText.gameObject.SetActive(false);
        dealerScoreText.gameObject.SetActive(false);
        //Enable to hide one of the dealer's cards by overlaying image of back of card
        hideCard.gameObject.SetActive(true);
        GameObject.Find("Deck").GetComponent<DeckScript>().Shuffle();
        playerScript.StartHand();
        dealerScript.StartHand();
        // Update the score displayed
        scoreText.text = "Hand : " + playerScript.handValue.ToString();
        // Adjust buttons visibility
        hitBtn.gameObject.SetActive(false);
        standBtn.gameObject.SetActive(false);
        dealBtn.gameObject.SetActive(false);
        hitBtn.gameObject.SetActive(true);
        standBtn.gameObject.SetActive(true);
        standBtnText.text = "Stand";
        roundText.text = "Round : " + roundCounter.ToString();
    }

    private void HitClicked()
    {   
        // Checks that there is still room on the table
        if (playerScript.cardIndex <= 6)
        {
            playerScript.GetCard();
            playerCardCounter++;
            scoreText.text = "Hand: " + playerScript.handValue.ToString();
            if (playerScript.handValue > 20) RoundOver();
        }
    }
    
    private void StandClicked()
    {
        standClicks++;
        if (standClicks > 1) RoundOver();
        HitDealer();
        standBtnText.text = "Call";
    }
    private void HitDealer()
    {
        while (dealerScript.handValue < 16 && dealerScript.cardIndex < 6)
        {
            // Dealer score update HUD
            dealerScript.GetCard();
            if (dealerScript.handValue > 20) RoundOver();
        }
    }

    private void RoundOver()
    {
        // Booleans (true/false) for bust and blackjack/21
        bool playerBust = playerScript.handValue > 21;
        bool dealerBust = dealerScript.handValue > 21;
        bool player21 = playerScript.handValue == 21;
        bool dealer21 = dealerScript.handValue == 21;
        
        // If stand has been clicked less than twice, no 21s or busts, quit function
        if (standClicks < 2 && !playerBust && !dealerBust && !player21 && !dealer21) return;
        bool roundOver = true;
        

        // All bust, bets returned
        if (playerBust && dealerBust)
        {
            mainText.text = "All Bust: Bets returned";
            playerScript.AdjustMoneyPlayer(pot / 2);
            dealerScript.AdjustMoneyDealer(pot / 2);
        }
        // if dealer handValue < player handValue then dealer wins
        else if (playerBust || (!dealerBust && dealerScript.handValue > playerScript.handValue))
        {
            mainText.text = "Dealer wins!";
            dealerScript.AdjustMoneyDealer(pot);
        }
        
        // if dealer busts, player didnt, or player has more points, player wins
        else if (dealerBust || playerScript.handValue > dealerScript.handValue)
        {
            mainText.text = "You win!";
            playerScript.AdjustMoneyPlayer(pot);
        }
        //Check for tie, return bets
        else if (playerScript.handValue == dealerScript.handValue)
        {
            mainText.text = "Draw: Bets returned";
            playerScript.AdjustMoneyPlayer(pot / 2);
            dealerScript.AdjustMoneyDealer(pot / 2);
        }
        else
        {
            roundOver = false;
        }

        // Set UI up for next move / hand / turn
        if (roundOver)
        {
            
            hitBtn.gameObject.SetActive(false);
            standBtn.gameObject.SetActive(false);
            betBtn.gameObject.SetActive(true);
            mainText.gameObject.SetActive(true);
            dealerScoreText.gameObject.SetActive(true);
            //hideCard.GetComponent<Renderer>().enabled = false;
            cashText.text = "£" + playerScript.GetPlayerMoney().ToString();
            standClicks = 0;
            dealerScoreText.text = "Hand: " + dealerScript.handValue.ToString();
            // Reveal dealer's hidden card
            hideCard.gameObject.SetActive(false);
            // To do implement round counter incrementation
            roundCounter = roundCounter + 1;
            roundText.text = "Round : " + roundCounter.ToString();
            betManagerScript.totalbet = 0;
            betManagerScript.currentBet = 0;
            potTotalText.text = "Pot Total : £";
            betsText.text = "Bet : £";
            pot = 0;
            cashText.text = "Credit : £" + playerScript.GetPlayerMoney().ToString();
            dealercashText.text = "Credit : £" + dealerScript.GetDealersMoney().ToString();
            gameOverCheck();
        }
    }

    private void gameOverCheck()
    {
        if (playerScript.GetPlayerMoney() == 0 || dealerScript.GetDealersMoney() == 0)
        {
            mainText.text = "Game Over!";
            mainText.gameObject.SetActive(true);
        }
    }

    private void BetClicked()
    {
        // Button visibility 
        betBtn.gameObject.SetActive(false);
        dealBtn.gameObject.SetActive(true);
        
        // Adjust pot
        
        pot = betManagerScript.totalbet;
        potTotalText.text = "Pot Total : £" + pot;
        cashText.text = "Credit : £" + playerScript.GetPlayerMoney().ToString();
        dealercashText.text = "Credit : £" + dealerScript.GetDealersMoney().ToString();
    }
}
