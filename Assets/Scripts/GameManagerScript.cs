using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
public class GameManagerScript : MonoBehaviour
{
    // Game buttons
    public Button betBtn;
    public Button dealBtn;
    public Button hitBtn;
    
    // Remember to keep naming conventions convention or cause problems with renaming
    [FormerlySerializedAs("stayBtn")] public Button standBtn;
    [FormerlySerializedAs("roundRessultBtn")] public Button roundResultBtn;
    public Button resetGameBtn;
    [FormerlySerializedAs("ExitGameBtn")] public Button exitGameBtn;
    
    // Access the Player and Dealers script
    public PlayerScript playerScript;
    public PlayerScript dealerScript;
    public BetManagerScript betManagerScript;
    
    //  Probability of next card bust variable  
    public ProbabiltyManagerScript probabiltyManagerScript;
    
    // Access Main Menu script
    public MainMenuEventsScript mainMenuEventsScript;
    
    // Text to access and update - HUD
    public TMP_Text scoreText;
    public TMP_Text dealerScoreText;
    [FormerlySerializedAs("betsText")] public TMP_Text potTotalText;
    public TMP_Text betsText;
    public TMP_Text cashText;
    public TMP_Text standBtnText;
    public TMP_Text roundText;
    public TMP_Text dealercashText;
    public TMP_Text bustProbability;
    public TMP_Text tutorialStepOneText;
    public TMP_Text tutorialStepTwoText;
    public TMP_Text tutorialStepThreeText;
    public TMP_Text tutorialStepFourText;
    public TMP_Text tutorialStepFiveText;
   
    //  Card hiding dealer's 1st card
    public GameObject hideCard;
    
    // How much is bet
    int pot = 0;
    
    // Intialising Round 
    public int roundCounter = 1;
    
     // If is tutorial shows steps overlay
     bool isTutorial = false;
     public void SetIsTutorial(bool isTutorialMode)
     {
         isTutorial = isTutorialMode;
     }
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
        exitGameBtn.onClick.AddListener((() => ResetGame(true)));
        resetGameBtn.onClick.AddListener((() => ResetGame(false)));
        roundResultBtn.onClick.AddListener(() => NewRound());
        
        //Enable to hide one of the dealer's cards by overlaying image of back of card
        hideCard.gameObject.SetActive(true);
    }
    // Start of Bet Functionality 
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
    // End of Bet Functionality 
    
    
    // Start of Deal Clicked Functionality
    private void DealClicked()
    {
        // Reset round, hide text, prep for new hand
        playerScript.ResetHand();
        dealerScript.ResetHand();
        // Hide deal hand score at start of deal
        roundResultBtn.gameObject.SetActive(false);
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
        dealBtn.gameObject.SetActive(false);
        hitBtn.gameObject.SetActive(true);
        standBtnText.text = "Stand";
        roundText.text = "Round : " + roundCounter.ToString();
        
        // if player's card are 17 or above show standBtn
        if (playerScript.handValue >= 17 &&  playerScript.handValue <= 21)
        {
            standBtn.gameObject.SetActive(true);
        }
        if (isTutorial)
        {
            bustProbability.gameObject.SetActive(true);
            tutorialStepThreeText.gameObject.SetActive(false);
            tutorialStepFourText.gameObject.SetActive(true);
            recalculateBustProbability();
        }
    }
    // End Deal Clicked Functionality

    // Start of Hit Clicked Functionality
    private void HitClicked()
    {
        
        // Checks that there is still room on the table
        if (playerScript.cardIndex <= 6)
        {
            playerScript.GetCard();
            scoreText.text = "Hand: " + playerScript.handValue.ToString();
            if (playerScript.handValue > 21) RoundOver();
            standBtn.gameObject.SetActive(false);
        }
        // if player's card are 17 or above show standBtn
        if (playerScript.handValue >= 17 &&  playerScript.handValue <= 21)
        {
            standBtn.gameObject.SetActive(true);
        }
        if (isTutorial)
        {
            tutorialStepFourText.gameObject.SetActive(false);
            recalculateBustProbability();
        }
    }
    
    private void HitDealer()
    {
        while (dealerScript.handValue < 17 ||  dealerScript.handValue < playerScript.handValue)
        {
            // Dealer score update HUD
            dealerScript.GetCard();
            if (dealerScript.handValue > 20) RoundOver();
        }
        standBtn.gameObject.SetActive(false);
        RoundOver();
    }
    // End Hit Clicked Functionality
    
    // Start of Stand Click Functionality
    private void StandClicked()
    {   
        if (isTutorial)
        {
            tutorialStepFourText.gameObject.SetActive(false);
            
        }
        standBtn.gameObject.SetActive(false);
        HitDealer();
    }
    // End of Stand Click Functionality
    
    // Round Over Check Functionality
    private void RoundOver()
    {
        standBtn.gameObject.SetActive(false);
        bustProbability.gameObject.SetActive(false);
        if (isTutorial)
        {
            tutorialStepFiveText.gameObject.SetActive(true);
        }
        
        // Booleans (true/false) for bust and blackjack/21
        bool playerBust = playerScript.handValue > 21;
        bool dealerBust = dealerScript.handValue > 21;
        bool player21 = playerScript.handValue == 21;
        bool dealer21 = dealerScript.handValue == 21;
        
        // If stand has been clicked less than twice, no 21s or busts, quit function
        // If (!playerBust && !dealerBust && !player21 && !dealer21) return;
        bool roundOver = true;
        

        // All bust, bets returned
        roundResultBtn.gameObject.SetActive(true);
        if (playerBust && dealerBust)
        {
            roundResultBtn.GetComponentInChildren<TMP_Text>().text = "All Bust: Bets returned";
            playerScript.AdjustMoneyPlayer(pot / 2);
            dealerScript.AdjustMoneyDealer(pot / 2);
            
        }
        // if dealer handValue < player handValue then dealer wins
        else if (playerBust)
        {
            roundResultBtn.GetComponentInChildren<TMP_Text>().text = "Bust Dealer wins!";
            dealerScript.AdjustMoneyDealer(pot);
            
        }
        else if (!dealerBust && dealerScript.handValue > playerScript.handValue)
        {
            roundResultBtn.GetComponentInChildren<TMP_Text>().text = "Dealer wins!";
            dealerScript.AdjustMoneyDealer(pot);
            
        }
        
        // if dealer busts, player didn't, or player has more points, player wins
        else if (dealerBust)
        {
            roundResultBtn.GetComponentInChildren<TMP_Text>().text = "Dealer Bust You win!";
            playerScript.AdjustMoneyPlayer(pot);
            
        }
        else if (playerScript.handValue > dealerScript.handValue)
        {
            roundResultBtn.GetComponentInChildren<TMP_Text>().text = "You win!";
            playerScript.AdjustMoneyPlayer(pot);
            
        }
        //Check for tie, return bets
        else if (playerScript.handValue == dealerScript.handValue)
        {
            roundResultBtn.GetComponentInChildren<TMP_Text>().text = "Draw: Bets returned";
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
            roundResultBtn.gameObject.SetActive(true);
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
    // End of Round Over Check Functionality
    
    // Resets Round and Game States Logic
    private void NewRound()
    {
        roundResultBtn.gameObject.SetActive(false);
        if (isTutorial)
        {
            tutorialStepFiveText.gameObject.SetActive(false);
            tutorialStepOneText.gameObject.SetActive(true);
        }
    }

    // Game over parameters 
    private void gameOverCheck()
    {
        if (playerScript.GetPlayerMoney() == 0 || dealerScript.GetDealersMoney() == 0)
        {
            if (dealerScript.GetDealersMoney() == 0)
            {
                roundResultBtn.GetComponentInChildren<TMP_Text>().text = "Game Over: You Win!";
            }
            else 
            {
                roundResultBtn.GetComponentInChildren<TMP_Text>().text = "Game Over: You Lose!";
            }
            roundResultBtn.gameObject.SetActive(true);
            roundResultBtn.onClick.AddListener((() => ResetGame(false)));
        }
    }

    private void ResetGame(bool shouldNavigateToMainMenu)
    {
        if (shouldNavigateToMainMenu)
        {
        // Hide all tutorial text
        tutorialStepOneText.gameObject.SetActive(false);
        tutorialStepTwoText.gameObject.SetActive(false);
        tutorialStepThreeText.gameObject.SetActive(false);
        tutorialStepFourText.gameObject.SetActive(false);
        tutorialStepFiveText.gameObject.SetActive(false);
        }
        // Reset player's and dealer's money
        playerScript.ResetHand();
        playerScript.ResetMoney();
        dealerScript.ResetHand();
        dealerScript.ResetMoney();
        cashText.text = "Credit : £" + playerScript.GetPlayerMoney();
        dealercashText.text = "Credit : £" + dealerScript.GetPlayerMoney();
        // Reset round counter
        roundCounter = 1;
        roundText.text = "Round : " + roundCounter.ToString();
        
        // Reset hand count etc
        scoreText.text = "Hand : " ;
        dealerScoreText.text = "Hand : " ;
        if (shouldNavigateToMainMenu)
        {
            mainMenuEventsScript.ShowMainMenu();
        }
        potTotalText.text = "Pot Total : £";
        betsText.text = "Bet : £";
        dealBtn.gameObject.SetActive(false);
        roundResultBtn.gameObject.SetActive(false);
        betManagerScript.totalbet = 0;
        betManagerScript.currentBet = 0;
    }
    // End of Resets Round and Game States Logic
    

    // MATHS CONTENT PRESENT HERE 
    private void recalculateBustProbability()
    {
        // Get player cards 
        int[] playerCardValues = new int[playerScript.hand.Length];

        for (int i = 0; i < playerScript.hand.Length; i++)
        {
            playerCardValues[i] = playerScript.hand[i].GetComponent<CardScript>().GetValueOfCard();
        }
        // Using Mathf.Round divide the value by the total and * it by 100 to get percentage 
        var result = (Mathf.Round(probabiltyManagerScript.CalculateBustProbability(playerCardValues) * 100)) / 100.0;
        // Using to string formatting to output as a percentage
        bustProbability.text = "Bust Probability : " + result.ToString("P0");
        bustProbability.gameObject.SetActive(true);
    }
}
