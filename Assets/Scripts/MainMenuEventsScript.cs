using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
public class MainMenuEventsScript : MonoBehaviour
{
    private UIDocument _document;

    private Button _tutorialButton;
    private Button _singlePlayerButton;
    
    private List<Button> _menuButtons = new List<Button>();
    
    private AudioSource _audioSource;
    
    public TMP_Text tutorialStepOneText;
    
    public GameManagerScript gameManager;

    private void Awake()
    {
        _audioSource =  GetComponent<AudioSource>();
        _document = GetComponent<UIDocument>();
        
        _tutorialButton = _document.rootVisualElement.Q<Button>("TutorialButton");
        _singlePlayerButton = _document.rootVisualElement.Q<Button>("SinglePlayerButton");
        
        _menuButtons = _document.rootVisualElement.Query<Button>().ToList();
        for (int i = 0; i < _menuButtons.Count; i ++)
        {
            _menuButtons[i].RegisterCallback<ClickEvent>(OnAllButtonsClicked);
        }
        
        _singlePlayerButton.RegisterCallback<ClickEvent>(OnSinglePlayerClick);
        _tutorialButton.RegisterCallback<ClickEvent>(OnTutorialClick);
    }

    private void OnSinglePlayerClick(ClickEvent clickEvent)
    {
        gameManager.SetIsTutorial(false);
        _document.gameObject.SetActive(false);
    }
    
    private void OnTutorialClick(ClickEvent clickEvent)
    {
        gameManager.SetIsTutorial(true);
        tutorialStepOneText.gameObject.SetActive(true);
        _document.gameObject.SetActive(false);
    }

    public void ShowMainMenu()
    {
        _document.gameObject.SetActive(true);
        Awake();
    }

    private void OnDisable()
    {
            for (int i = 0; i < _menuButtons.Count; i++)
            {
                _menuButtons[i].UnregisterCallback<ClickEvent>(OnAllButtonsClicked);
            }
    }

    private void OnAllButtonsClicked(ClickEvent evt)
    {
        _audioSource.Play();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
