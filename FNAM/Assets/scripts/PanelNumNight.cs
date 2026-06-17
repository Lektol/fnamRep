using System.Collections;
using TMPro;
using UnityEngine;

public class PanelNumNight : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI numNightText;
    [SerializeField] private float sec;
    
    void Start()
    {
        numNightText.text = SystemGame.Night + " ночь"; 
        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {  
        yield return new WaitForSeconds(sec);
        EventManager.StartGameEvent();
        gameObject.SetActive(false);
    }
}
