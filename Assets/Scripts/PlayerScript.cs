using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    //  --- This script is for BOTH the player and the dealer
    
    // Get other scripts
    public CardScript cardScript;
    public DeckScript deckScript;
    
    // Total Value of the player / dealer's hand
    public int handValue = 0;
    public int dealerhandValue = 0;
    
    // Betting Currency (Chips / Money) 
    private int money = 1000;
    
    // Array of card objects on the table
    public GameObject[] hand;
    //Index of next card to be turned over
    public int cardIndex = 0;
    // Tracking aces for 1 to 11 conversions
    List<CardScript> aceList = new List<CardScript>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartHand()
    {
        GetCard();
        GetCard();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    // Add a hand to the player / dealer's hand
    public int GetCard()
    {
        // Get a card, use deal card to assign sprite and value to card on table
       int cardValue = deckScript.DealCard(hand[cardIndex].GetComponent<CardScript>());
       // Show card in game screen
       hand[cardIndex].GetComponent<Renderer>().enabled = true;
       //Add card value to running total of the hand
       handValue += cardValue;
       //If card value is 1, it is an ace 
       if (cardValue == 1)
       {
           aceList.Add(hand[cardIndex].GetComponent<CardScript>());
       }
        // Check if we should use an 11 instead of a 1
       AceCheck();
       cardIndex++;
       return handValue;
    }

    // Search for needed ace conversions, 1 to 11 or 11 to 1
    public void AceCheck()
    {
        // for each ace in list check
        foreach (CardScript ace in aceList)
        {
            if (handValue + 10 < 22 && ace.GetValueOfCard() == 1)
            {
                ace.SetValue(11);
                handValue += 10;
            } else if (handValue > 21 && ace.GetValueOfCard() == 11)
            {
                // if converting, adjust gameobject value and hand value
                ace.SetValue(1);
                handValue -= 10;
            }
        }
    }

    // Add or subtract from credits, for bets player
    public void AdjustMoneyPlayer(int amount)
    {
        money += amount;
    }
    // Output players current money amount
    public int GetPlayerMoney()
    {
        return money;
    }
    // Add or subtract from credits, for bets dealer
    public void AdjustMoneyDealer(int amount)
    {
        money += amount;
    }
    // Output dealers current money amount
    public int GetDealersMoney()
    {
        return money;
    }
    // Hides all cards, resets the needed variables
    public void ResetHand()
    {
        for(int i = 0; i < hand.Length; i++)
        {
            hand[i].GetComponent<CardScript>().ResetCard();
            hand[i].GetComponent<Renderer>().enabled = false;
        }
        cardIndex = 0;
        handValue = 0;
        aceList = new List<CardScript>();
    }

    // Reset money for both dealer and player to set amount on return to main menu or if reset button clicked
    public void ResetMoney()
    {
        money = 1000;
    }
}