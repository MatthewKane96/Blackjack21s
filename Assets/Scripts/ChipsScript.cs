using UnityEngine;
using UnityEngine.UI;

public class ChipButtonScript : MonoBehaviour
{
    public int chipValue;
    public BetManagerScript betManager;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
            
            betManager.ChipButtonClicked(chipValue)
        );
    }
}