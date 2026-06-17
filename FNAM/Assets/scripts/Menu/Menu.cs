using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class Menu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI num_night_text;
    [SerializeField] private TextMeshProUGUI TextRecords;
    [SerializeField] private TextMeshProUGUI TextNumNight;
    [SerializeField] private GameObject DelAllDataAreYouSurePanel;
    private SaveManager saveManager;

    void Start()
    {
        int night = SystemGame.Night;
        num_night_text.text = "Ночь " + night;
        saveManager = GetComponent<SaveManager>();
    }
    public void Play()
    {
        int night = SystemGame.Night;
        if(night == 1)
        {
            SceneManager.LoadScene("MiniGame1");
        }
        else if(night == 3)
        {
            SceneManager.LoadScene("MiniGame2");
        }
        else
        {
            SceneManager.LoadScene("Night");
        }
        
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void DelAllDataStep1()
    {
        DelAllDataAreYouSurePanel.SetActive(true);
    }

    public void DelAllDataStep2()
    {
        saveManager.DelAllData();
        TextRecords.text = "";
        TextNumNight.text = "Ночь 1";
        DelAllDataAreYouSurePanel.SetActive(false);
    }

    public void OtmenaDelAllData()
    {
        DelAllDataAreYouSurePanel.SetActive(false);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
