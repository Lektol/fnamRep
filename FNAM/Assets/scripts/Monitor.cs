using UnityEngine;

public class Monitor : MonoBehaviour
{
    [SerializeField] private GameObject[] MonitorItems;
    [SerializeField] private Energy _energy;

    void Start()
    {
        _energy.ONenergyDown += MonitorOff;
    }
    void MonitorOff()
    {
        foreach(GameObject item in MonitorItems)
        {
            item.SetActive(false);
        }
    }

    public void OnDestroy()
    {
        _energy.ONenergyDown -= MonitorOff;
    }
}
