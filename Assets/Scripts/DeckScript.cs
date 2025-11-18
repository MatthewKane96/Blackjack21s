using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class DeckScript : MonoBehaviour
{
    public Sprite[] cardSprites;
    public int[] cardValues = new int[53];
    public int currentIndex = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetCardValues();
    }

    // Update is called once per frame
    
    void GetCardValues()
    {
        int num = 0;
        // Loop to assign values to the cards
        for (int i = 0; i < cardValues.Length; i++)
        {
            num = i;
            // count to the amount of cards, 52
            num %= 13;
            // If there is a remainder after x/13 then remainder
            // is used as the value, unless over 10, then use 10
            if (num > 10 || num ==0)
            {
                num = 10;
            }
            cardValues[i] = num++;
        }
        currentIndex = 1;
    }

    public void Shuffle()
    {
        // Standard array data swapping technique
        for (int i = cardValues.Length -1; i > 0; --i)
        {
            int j = Mathf.FloorToInt(Random.Range(0.0f,1.0f) * (cardValues.Length - 1)) + 1;
            Sprite face = cardSprites[j];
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
