using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;

public class ProbabiltyManagerScript : MonoBehaviour

{
    public DeckScript deckScript;
    
    int GetBestHandValue(int[] hand)
    {
        int total = 0;
        int aceCount = 0;

        foreach (var card in hand)
        {
            if (card == 1)
            {
                aceCount++;
                total += 11;
            }
            else
            {
                total += card; // Face cards should be 10
            }
        }

        // Downgrade aces from 11 → 1 if needed
        while (total > 21 && aceCount > 0)
        {
            total -= 10;
            aceCount--;
        }

        return total;
    }


    // MATHS CONTENT PRESENT HERE
    public float CalculateBustProbability(int[] playerHand)
    {
        int handValue = GetBestHandValue(playerHand);
        int totalRemainingCards = 0;
        int bustCards = 0;
        int[] remainingDeckCardValues = new int[deckScript.getRemainingCards().Length];

        for (int i = 0; i < deckScript.getRemainingCards().Length; i++)
        {
            remainingDeckCardValues[i] = deckScript.getRemainingCards()[i];
        }
        // Iterate through each possible card value still left in the deck
        foreach (var card in remainingDeckCardValues)
        {
            
            int count = card;
            // Skip card values that no longer exist in the deck
            if (count <= 0) continue;
            // Track total number of cards remaining
            totalRemainingCards += count;
            // Calculate new hand value if this card is drawn
            int newTotal = handValue + card;

            // Special handling for Ace (value = 1)
            // Ace can count as 11 if it doesn't cause a bust

            if (card == 1)
            {
                // Ace can be 1 or 11 — pick best
                newTotal = handValue + 11;
                if (newTotal > 21)
                    newTotal = handValue + 1;
            }
            // If counting Ace as 11 busts, fall back to 1
            if (newTotal > 21)
                bustCards += count;
        }
        // Avoid division by zero if the deck is empty
        if (totalRemainingCards == 0)
            return 0f;
        // Bust probability = bust-causing cards / total remaining cards
        return (float)bustCards / totalRemainingCards;
    }
}

    

