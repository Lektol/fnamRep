using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Energy : MonoBehaviour
{
    public float ENERGY
    {
        get{ return energy; } 
        private set
        {
        energy = value;
        energyText.text = (value - (value % 1)) + "%"; 
        _UIbatery.CheckLevels((value - (value % 1)));
        }
    }
    private float energy = 100;
    [SerializeField] private float sec = 2f;
    [SerializeField] private TextMeshProUGUI energyText;
    [SerializeField] private TextMeshProUGUI usageText;
    public float using_energy = 0.125f;
    public int Usage
    {
        get{ return usage; }
        set
        {
            usage = value;
            usageText.text = "Использование: " + usage;
        }
    }
    private int usage = 1;
    public event Action ONenergyDown;

    //энергии хоп и нет
    [SerializeField] private Light[] roomLights;
    [SerializeField] private GameObject[] pointLights;
    private AudioSource _audioSource;
    private UIbatery _UIbatery;
    [SerializeField] AudioClip powerDownSound;

    void Awake()
    {
        energy = 100f;
        using_energy = 0.125f;
        usage = 1;
    }

    void Start()
    {
        //usageText = TextMeshProUGUI.Find("Canvas");
        energyText.text = "100%";
        usageText.text = "Использование: 1";
        _audioSource = GetComponent<AudioSource>();
        _UIbatery = GetComponent<UIbatery>();

        EventManager.ONstartGame += StartEnergySystem;
    }

    public void OnDisable()
    {
        EventManager.ONstartGame -= StartEnergySystem;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ENERGY -= 5;
        }
    }

    void StartEnergySystem()
    {
        StartCoroutine(StartEnergy(sec));
    }

    IEnumerator StartEnergy(float sec)
    {
        yield return new WaitForSeconds(sec);
        ENERGY -= using_energy;
        if(ENERGY < 1)
        {
            NoEnergy();
            energyText.text = "0%";
        }
        else
        {
            //energyText.text = (ENERGY - (ENERGY % 1)) + "%";
            //Debug.Log(ENERGY);
            StartCoroutine(StartEnergy(sec));
        }
    }

    public void NoEnergy()
    {
        ONenergyDown?.Invoke();
        _audioSource.clip = powerDownSound;
        _audioSource.Play();


        foreach(GameObject pointLight in pointLights)
        {
            if(pointLight.activeSelf == true)
            {
                pointLight.SetActive(false);
            }
        }

        using_energy = 0;
        usage = 0;

        roomLights[0].intensity = 0.2f;
        roomLights[1].intensity = 0.2f;
    }
    
}
