using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    // Game buttons
    public Button dealBtn;
    public Button betBtn;
    public Button hitBtn;
    public Button standBtn;
    
    private int standClicks = 0;
    
    //Access the Player and Dealers script
    public PlayerScript playerScript;
    public PlayerScript dealerScript;
    
    // public Text to access and update - HUD
    public Text scoreText;
    public Text dealerScoreText;
    public Text betsText;
    public Text cashText;
    // public Text mainText
    public Text standBtnText;
    
    //  Card hiding dealer's 1st card
    public GameObject hidecard;
    // How much is bet
    private int pot = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Add  on click listeners to the buttons
        dealBtn.onClick.AddListener(() => DealClicked());
        hitBtn.onClick.AddListener(() => HitClicked());
        standBtn.onClick.AddListener(() => StandClicked());
        //betBtn.onClick.AddListener(() => BetClicked());
    }

        
    private void DealClicked()
    {
        // Hide deal hand score at start of deal
        dealerScoreText.gameObject.SetActive(false);
        GameObject.Find("Deck").GetComponent<DeckScript>().Shuffle();
        playerScript.StartHand();
        dealerScript.StartHand();
        // Update the score displayed
        scoreText.text = "Hand : " + playerScript.handValue.ToString();
        dealerScoreText.text = "Hand : " + dealerScript.handValue.ToString();
        // Game flow and aestetics adjust buttons visibility 
        dealBtn.gameObject.SetActive(false);
        hitBtn.gameObject.SetActive(true);
        standBtn.gameObject.SetActive(true);
        standBtnText.text = "Stay";
        
        // Set standard pot size adjust to buttons minimum 1 and max all in
        pot = 40;
        betsText.text - pot.ToString();
        //playerScript.AdjustCredits(-20);
        //cashText.text = playerScript.GetMoney();
    }

    private object BetClicked()
    {
        throw new System.NotImplementedException(). ToString();
    }

    private object HitClicked()
    {   
        // Checks that there is still room on the table
        if (playerScript.GetCard() <= 6)
        {
            playerScript.GetCard();
        }
    }
    
    private object StandClicked()
    {
        standClicks++;
        if (standClicks > 1) Debug.Log("end function");
        HitDealer();
        standBtnText.text = "Call";
    }

    private void HitDealer()
    {
        while (dealerScript.handValue < 16 && dealerScript.cardIndex < 6)
        {
            dealerScript.GetCard();
            // Dealer score update HUD
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
