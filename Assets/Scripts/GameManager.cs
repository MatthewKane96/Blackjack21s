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
    public Button betMinimumBtn;
    public Button betMaximumBtn;
    public Button betClearBtn;
    public Button oneBtn;
    public Button fiveBtn;
    public Button tenBtn;
    public Button twentyBtn;
    public Button fiftyBtn;
    public Button hundredBtn;
    public Button thousandBtn;
    
    public Button hitBtn;
    // Remember to keep naming conventions convention or cause problems with renaming
    [FormerlySerializedAs("stayBtn")] public Button standBtn;
    
    private int standClicks = 0;
    
    //Access the Player and Dealers script
    public PlayerScript playerScript;
    public PlayerScript dealerScript;
    
    // public Text to access and update - HUD
    public TMP_Text scoreText;
    public TMP_Text dealerScoreText;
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
        dealBtn.onClick.AddListener(() => DealClicked());
        betBtn.gameObject.SetActive(false);
        betBtn.onClick.AddListener(() => BetClicked());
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
        betBtn.gameObject.SetActive(true);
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
        // Set standard pot size adjust to buttons minimum 1 and max all in
        pot = 40;
        betsText.text = "Bets: £" + pot.ToString();
        playerScript.AdjustMoneyPlayer(-20);
        cashText.text = "Credit : £" + playerScript.GetPlayerMoney().ToString();
        dealerScript.AdjustMoneyDealer(-20);
        dealercashText.text = "Credit : £" + dealerScript.GetDealersMoney().ToString();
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
        
        // Natural Blackjack for player and dealer to do
        // bool player21 = playerScript.handValue == 21 && playerScript.standclicks ;
        // bool dealernatural21 = dealerScript.handValue == 21 && dealerScript.standclicks ;
        
        // If stand has been clicked less than twice, no 21s or busts, quit function
        if (standClicks < 2 && !playerBust && !dealerBust && !player21 && !dealer21) return;
        bool roundOver = true;
        // All bust, bets returned
        if (playerBust && dealerBust)
        {
            mainText.text = "All Bust: Bets returned";
            playerScript.AdjustMoneyPlayer(pot / 2);
        }
        // if dealer handValue < player handValue then dealer wins
        else if (playerBust || (!dealerBust && dealerScript.handValue > playerScript.handValue))
        {
            mainText.text = "Dealer wins!";
        }
        // if player busts over 21, dealer didnt, or if dealer has lower handValue, dealer wins
        //else if (playerBust || (!dealerBust && dealerScript.handValue > playerScript.handValue))
       // {
       //     mainText.text = "Bust Dealer wins!";
       // }
        // if dealer busts, player didnt, or player has lower handValue, player wins
        //else if (dealerBust || playerScript.handValue > dealerScript.handValue)
       // {
          //  mainText.text = "Dealer Bust You win!";
          //  playerScript.AdjustMoneyPlayer(pot);
        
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
            dealBtn.gameObject.SetActive(true);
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
        }
    }

    private void BetClicked()
    {
        Text newBet = betBtn.GetComponentInChildren(typeof(Text)) as Text;
        int intBet = int.Parse(newBet.text.ToString().Remove(0, 1));
        playerScript.AdjustMoneyPlayer(-intBet);
        cashText.text = "£" + playerScript.GetPlayerMoney().ToString();
        pot += (intBet * 2);
        betsText.text = "Bets: £" + pot.ToString();
    }
}
