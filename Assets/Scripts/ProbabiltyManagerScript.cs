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


    public float CalculateBustProbability(
        int[] playerHand
        
    )
    {
        int handValue = GetBestHandValue(playerHand);
        int totalRemainingCards = 0;
        int bustCards = 0;
        int[] values = new int[deckScript.getRemainingCards().Length];

        for (int i = 0; i < deckScript.getRemainingCards().Length; i++)
        {
            values[i] = deckScript.getRemainingCards()[i];
        }

        foreach (var kvp in values)
        {
            int cardValue = kvp;
            int count = kvp;

            if (count <= 0) continue;

            totalRemainingCards += count;

            int newTotal = handValue + cardValue;

            // Special handling for Ace
            if (cardValue == 1)
            {
                // Ace can be 1 or 11 — pick best
                newTotal = handValue + 11;
                if (newTotal > 21)
                    newTotal = handValue + 1;
            }

            if (newTotal > 21)
                bustCards += count;
        }

        if (totalRemainingCards == 0)
            return 0f;

        return (float)bustCards / totalRemainingCards;
    }

}
    

