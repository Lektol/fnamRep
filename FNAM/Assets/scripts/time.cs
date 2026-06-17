using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class time : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textTime;
    [SerializeField] private GameObject winPanel;
    private int hour;
    private int minute;

    void Start()
    {
        StartCoroutine(TIME());
    }

    
    IEnumerator TIME()
    {
        yield return new WaitForSeconds(1f);
        minute += 1;
        if(minute == 70)
        {
            hour += 1;
            minute = 0;
        }
        textTime.text = hour+" am";
        if(hour != 6)
        {
            StartCoroutine(TIME());
        }
        else if(SystemGame.IsJumpscare == false)
        {
            EventManager.WinEvent();
            winPanel.SetActive(true);
        }
        
    }
}
