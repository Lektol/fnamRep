using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class Records : MonoBehaviour
{
    [SerializeField] private GameObject Panel;
    [SerializeField] private TextMeshProUGUI Text;
    private int index;
    public static List<string> Records_List = new List<string>();
    private bool IsOpen;
    private AudioSource _audioSource;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void UseRecords()
    {
        if (Records_List != null && Records_List.Count > 0)
        {
            Text.text = Records_List[0];
        }
        if (IsOpen)
        {
            Panel.SetActive(false);
        }
        else
        {
            Panel.SetActive(true);
        }
        IsOpen = !IsOpen;
        _audioSource.Play();
    }

    public void GoRight()
    {
        if (index == Records_List.Count - 1)
        {
            index = 0;
        }
        else
        {
            index += 1;
        }
        Text.text = Records_List[index];
        _audioSource.Play();
    }
    public void GoLeft()
    {
        if (index == 0)
        {
            index = Records_List.Count - 1;
        }
        else
        {
            index -= 1;
        }
        Text.text = Records_List[index];
        _audioSource.Play();
    }
}
