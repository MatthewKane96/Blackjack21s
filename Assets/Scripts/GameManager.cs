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
    public Button betBtn;
    public Button dealBtn;
    public Button hitBtn;
    // Remember to keep naming conventions convention or cause problems with renaming
    [FormerlySerializedAs("stayBtn")] public Button standBtn;
    public Button ExitGameBtn;
    public Button roundRessultBtn;
    //Access the Player and Dealers script
    public PlayerScript playerScript;
    public PlayerScript dealerScript;
    public BetManagerScript betManagerScript;
    public MainMenuEvents mainMenuEventsScript;
    // public Text to access and update - HUD
    public TMP_Text scoreText;
    public TMP_Text dealerScoreText;
    [FormerlySerializedAs("betsText")] public TMP_Text potTotalText;
    public TMP_Text betsText;
    public TMP_Text cashText;
    public TMP_Text standBtnText;
    public TMP_Text roundText;
    public TMP_Text dealercashText;
    public TMP_Text tutorialStepOneText;
    public TMP_Text tutorialStepTwoText;
    public TMP_Text tutorialStepThreeText;
    public TMP_Text tutorialStepFourText;
    public TMP_Text tutorialStepFiveText;
    
    
    
    // Add Probability of next card bust variable  
    
    //  Card hiding dealer's 1st card
    public GameObject hideCard;
    // How much is bet
    int pot = 0;
    // Intialising Round 
    public int roundCounter = 1;

     
     bool isTutorial = false;
    void Start()
    {
        if (isTutorial)
        {
            tutorialStepOneText.gameObject.SetActive(true);
        }
            
        // Add  on click listeners to the buttons and // Declutter UI upon game start  
        betBtn.onClick.AddListener(() => BetClicked());
        dealBtn.onClick.AddListener(() => DealClicked());
        hitBtn.gameObject.SetActive(false);
        hitBtn.onClick.AddListener(() => HitClicked());
        standBtn.gameObject.SetActive(false);
        standBtn.onClick.AddListener(() => StandClicked());
        ExitGameBtn.onClick.AddListener((() => ResetGame()));
        roundRessultBtn.onClick.AddListener(() => NewRound());
        //Enable to hide one of the dealer's cards by overlaying image of back of card
        hideCard.gameObject.SetActive(true);
    }

    public void SetIsTutorial(bool isTutorialMode)
    {
        isTutorial = isTutorialMode;
    }
        
    private void DealClicked()
    {

        if (isTutorial)
        {
            tutorialStepThreeText.gameObject.SetActive(false);
            tutorialStepFourText.gameObject.SetActive(true);
        }
        
        // Reset round, hide text, prep for new hand
        playerScript.ResetHand();
        dealerScript.ResetHand();
        // Hide deal hand score at start of deal
        
        roundRessultBtn.gameObject.SetActive(false);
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
        
        // if the player's cards are below 17 they have to hit
        bool showStandBtn = playerScript.handValue >= 17;
        standBtn.gameObject.SetActive(showStandBtn);

        dealBtn.gameObject.SetActive(false);
        hitBtn.gameObject.SetActive(true);
        standBtnText.text = "Stand";
        roundText.text = "Round : " + roundCounter.ToString();
    }

    private void HitClicked()
    {
        if (isTutorial)
        {
            tutorialStepFourText.gameObject.SetActive(false);
        }
        // Checks that there is still room on the table
        if (playerScript.cardIndex <= 6)
        {
            playerScript.GetCard();
            scoreText.text = "Hand: " + playerScript.handValue.ToString();
            if (playerScript.handValue > 20) RoundOver();
        }
        
        // if player's card are 17 or above show standBtn
        if (playerScript.handValue >= 17)
        {
            standBtn.gameObject.SetActive(true);
        }
    }
    
    private void StandClicked()
    {   
        if (isTutorial)
        {
            tutorialStepFourText.gameObject.SetActive(false);
            
        }
        standBtn.gameObject.SetActive(false);
        HitDealer();
    }
    private void HitDealer()
    {
        Debug.Log("HitDealer before hitting" + dealerScript.handValue);
        while (dealerScript.handValue < 17 ||  dealerScript.handValue < playerScript.handValue)
        {
            Debug.Log("HitDealer" + dealerScript.handValue);
            // Dealer score update HUD
            dealerScript.GetCard();
            if (dealerScript.handValue > 20) RoundOver();
        }
        RoundOver();
    }

    private void RoundOver()
    {
        if (isTutorial)
        {
            tutorialStepFiveText.gameObject.SetActive(true);
        }
        standBtn.gameObject.SetActive(false);
        
        // Booleans (true/false) for bust and blackjack/21
        bool playerBust = playerScript.handValue > 21;
        bool dealerBust = dealerScript.handValue > 21;
        bool player21 = playerScript.handValue == 21;
        bool dealer21 = dealerScript.handValue == 21;
        
        // If stand has been clicked less than twice, no 21s or busts, quit function
        //if (!playerBust && !dealerBust && !player21 && !dealer21) return;
        bool roundOver = true;
        

        // All bust, bets returned
        roundRessultBtn.gameObject.SetActive(true);
        if (playerBust && dealerBust)
        {
            roundRessultBtn.GetComponentInChildren<TMP_Text>().text = "All Bust: Bets returned";
            playerScript.AdjustMoneyPlayer(pot / 2);
            dealerScript.AdjustMoneyDealer(pot / 2);
        }
        // if dealer handValue < player handValue then dealer wins
        else if (playerBust || (!dealerBust && dealerScript.handValue > playerScript.handValue))
        {
            roundRessultBtn.GetComponentInChildren<TMP_Text>().text = "Dealer wins!";
            dealerScript.AdjustMoneyDealer(pot);
        }
        
        // if dealer busts, player didnt, or player has more points, player wins
        else if (dealerBust || playerScript.handValue > dealerScript.handValue)
        {
            roundRessultBtn.GetComponentInChildren<TMP_Text>().text = "You win!";
            playerScript.AdjustMoneyPlayer(pot);
        }
        //Check for tie, return bets
        else if (playerScript.handValue == dealerScript.handValue)
        {
            roundRessultBtn.GetComponentInChildren<TMP_Text>().text = "Draw: Bets returned";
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
            roundRessultBtn.gameObject.SetActive(true);
            dealerScoreText.gameObject.SetActive(true);
            //hideCard.GetComponent<Renderer>().enabled = false;
            cashText.text = "£" + playerScript.GetPlayerMoney().ToString();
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

    private void NewRound()
    {
        roundRessultBtn.gameObject.SetActive(false);
        if (isTutorial)
        {
            tutorialStepFiveText.gameObject.SetActive(false);
            tutorialStepOneText.gameObject.SetActive(true);
        }
    }

    private void gameOverCheck()
    {
        if (playerScript.GetPlayerMoney() == 0 || dealerScript.GetDealersMoney() == 0)
        {
            roundRessultBtn.GetComponentInChildren<TMP_Text>().text = "Game Over!";
            roundRessultBtn.gameObject.SetActive(true);
            // add delay or button here to reset game
            ResetGame();
        }
    }

    private void ResetGame()
    {
        // Hide all tutorial text
        tutorialStepOneText.gameObject.SetActive(false);
        tutorialStepTwoText.gameObject.SetActive(false);
        tutorialStepThreeText.gameObject.SetActive(false);
        tutorialStepFourText.gameObject.SetActive(false);
        tutorialStepFiveText.gameObject.SetActive(false);
        // Reset player dealer money
        playerScript.ResetHand();
        playerScript.ResetMoney();
        dealerScript.ResetHand();
        dealerScript.ResetMoney();
        cashText.text = "Credit : £" + playerScript.GetPlayerMoney();
        dealercashText.text = "Credit : £" + dealerScript.GetPlayerMoney();
        // Reset round counter
        roundCounter = 1;
        roundText.text = "Round : " + roundCounter.ToString();
        // Reset win lose text
        
        // Reset hand count etc
        scoreText.text = "Hand : " ;
        dealerScoreText.text = "Hand : " ;
        mainMenuEventsScript.ShowMainMenu();
        potTotalText.text = "Pot Total : £";
        betsText.text = "Bet : £";
        dealBtn.gameObject.SetActive(false);
        betManagerScript.totalbet = 0;
        betManagerScript.currentBet = 0;
    }

    private void BetClicked()
    {
        dealBtn.gameObject.SetActive(true);
        if (isTutorial)
        {
            tutorialStepTwoText.gameObject.SetActive(false);
            tutorialStepThreeText.gameObject.SetActive(true);
        }

    // Button visibility 
        betBtn.gameObject.SetActive(false);
        dealBtn.gameObject.SetActive(true);
        
        // Adjust pot
        
        pot = betManagerScript.totalbet;
        potTotalText.text = "Pot Total : £" + pot;
        cashText.text = "Credit : £" + playerScript.GetPlayerMoney().ToString();
        dealercashText.text = "Credit : £" + dealerScript.GetDealersMoney().ToString();
    }
    
    private void OnEnable()
    {
        betManagerScript.OnAnyBetButtonClicked += OnBetPlaced;
    }

    private void OnDisable()
    {
        betManagerScript.OnAnyBetButtonClicked -= OnBetPlaced;
    }

    private void OnBetPlaced()
    {
        if (isTutorial)
        {
            tutorialStepOneText.gameObject.SetActive(false);
            tutorialStepTwoText.gameObject.SetActive(true);
        }
        betBtn.gameObject.SetActive(true);
    }
}
