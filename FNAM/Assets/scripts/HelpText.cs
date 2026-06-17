using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HelpText : MonoBehaviour
{
    private Animator _anim;
    [SerializeField] private TextMeshProUGUI helpText;
    [SerializeField] private string[] text1night;
    [SerializeField] private string[] text2night;
    [SerializeField] private string[] text3night;
    [SerializeField] private string[] text4night;
    [SerializeField] private string[] text5night;
    private string [][] massiveOftextNights = new string[5][];
    [SerializeField] private float promeshutok_meshdu_textami;
    [SerializeField] private float koefficient_delenia;
    [SerializeField] private string MessageEnnard2Night;

    void Start()
    {
        _anim = GetComponent<Animator>();
        EventManager.ONstartGame += StartAnim;
        massiveOftextNights[0] = text1night;
        massiveOftextNights[1] = text2night;
        massiveOftextNights[2] = text3night;
        massiveOftextNights[3] = text4night;
        massiveOftextNights[4] = text5night;
    }

    void StartAnim()
    {
        int night = SystemGame.Night;
        StartCoroutine(TestFunc(night));
        if(SystemGame.Night == 2)
        {
            StartCoroutine(EnnarsMessage2Night());
        }else if(SystemGame.Night == 5)
        {
            RedColor();
        }
        //_anim.SetTrigger(""+night);
    }
    IEnumerator TestFunc(int num_night)
    {
        foreach (string text in massiveOftextNights[num_night - 1])
        {
            helpText.text = text;
            _anim.SetTrigger("HelpTextOpen");
            int count_arches = text.Length;
            float sec;
            if(count_arches <= koefficient_delenia)
            {
                sec = 3f;
            }
            else
            {
                sec = count_arches / koefficient_delenia;
            }
            yield return new WaitForSeconds(sec);
            _anim.SetTrigger("HelpTextClose");
            yield return new WaitForSeconds(promeshutok_meshdu_textami);
        }
    }

    void OnDestroy()
    {
        EventManager.ONstartGame -= StartAnim;
    }

    IEnumerator EnnarsMessage2Night()
    {
        yield return new WaitForSeconds(400f);
        RedColor();
        helpText.text = MessageEnnard2Night;
        _anim.SetTrigger("HelpTextOpen");
        yield return new WaitForSeconds(5f);
        _anim.SetTrigger("HelpTextClose");
    }

    public void RedColor()
    {
        helpText.color = new Color(255, 0, 0);
    }

}
