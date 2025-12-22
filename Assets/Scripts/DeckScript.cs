using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class DeckScript : MonoBehaviour
{
    public Sprite[] cardSprites;
    int[] cardValues = new int[52];
    int currentIndex = 0;
    
    void Start()
    {
        GetCardValues();
    }

    public int[] getRemainingCards()
    {
        return cardValues;
    }
    void GetCardValues()
    {
        // Loop through all 52 cards (assumes 13 cards per suit)
        for (int i = 0; i < cardSprites.Length; i++)
        {
            // Determine rank 0–12 (Ace = 0, 2 = 1, ..., King = 12)
            int rank = i % 13;

            int value;

            if (rank == 0)
            {
                // Ace → 1 (or 11 can be handled in hand calculation)
                value = 1;
            }
            else if (rank >= 10)
            {
                // Jack, Queen, King → 10
                value = 10;
            }
            else
            {
                // 2–10 → rank + 1
                value = rank + 1;
            }

            cardValues[i] = value;
        }
    }

    public void Shuffle()
    {
        // Standard array data swapping technique for card faces sprites 
        for (int i = cardSprites.Length -1; i > 0; --i)
        {
            int j = Mathf.FloorToInt(Random.Range(0.0f,1.0f) * cardSprites.Length - 1) + 1;
            Sprite face = cardSprites[i];
            cardSprites[i] = cardSprites[j]; 
            cardSprites[j]  = face;
            
            int value = cardValues[i];
            cardValues[i] = cardValues[j];
            cardValues[j] = value;
        }
        currentIndex = 1;
    }

    public int DealCard(CardScript cardScript)
    {
        cardScript.SetSprite(cardSprites[currentIndex]);
        cardScript.SetValue(cardValues[currentIndex++]);
        currentIndex++;
        return cardScript.GetValueOfCard();
    }

    public Sprite GetCardBack()
    {
        return cardSprites[0];
    }
 }
