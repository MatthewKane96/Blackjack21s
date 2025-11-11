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
    public Button stayBtn;
    
    public int standClicks = 0;
    
    //Access the Player and Dealers script
    public PlayerScript playerScript;
    public PlayerScript dealerScript;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Add  on click listeners to the buttons
        dealBtn.onClick.AddListener(() => DealClicked());
        hitBtn.onClick.AddListener(() => HitClicked());
        stayBtn.onClick.AddListener(() => StayClicked());
        betBtn.onClick.AddListener(() => BetClicked());
    }

        
    private void DealClicked()
    {
        GameObject.Find("Deck").GetComponent<DeckScript>().Shuffle();
        playerScript.StartHand();
        dealerScript.StartHand();
    }

    private object BetClicked()
    {
        throw new System.NotImplementedException();
    }

    private object HitClicked()
    {
        throw new System.NotImplementedException();
    }
    private object StayClicked()
    {
        throw new System.NotImplementedException();
    }

    

    
    // Update is called once per frame
    void Update()
    {
        
    }
}
