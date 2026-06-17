using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public string _filepath;
    
    private SaveData saveData = new SaveData();

    void Awake()
    {
        _filepath = Path.Combine(Application.persistentDataPath, "NEWdata.json"); //dataPath <-в редактор   persistentDataPath
        Debug.Log("Проверка");

        if (File.Exists(_filepath))
        {
            if (SystemGame.IsWin)
            {
                SaveData();
                SystemGame.IsWin = false;
                Debug.Log("Сохранил новые данные");
            }
            LoadData();
            Debug.Log("Загрузил данные");
        }
        else
        {
            SaveData();
            Debug.Log("Сохранил данные");
        }
    }

    public void SaveData()
    {
        saveData.Night = SystemGame.Night;
        saveData.Records_List_Opened = Records.Records_List;
        saveData.Records_List_Closed = Archive.records;
        File.WriteAllText(_filepath, JsonUtility.ToJson(saveData));
    }

    public void DelAllData()
    {
        Debug.Log("Начинаю");
        saveData.Night = 1;
        SystemGame.Night = 1;
        Debug.Log("Установил ночь");
        foreach(string record in saveData.Records_List_Opened)
        {
            saveData.Records_List_Closed.Add(record);
        }
        saveData.Records_List_Opened.Clear();
        Debug.Log("Установил в сэйвДате");
        foreach(string record in Records.Records_List)
        {
            Archive.records.Add(record);
        }
        Records.Records_List.Clear();
        Debug.Log("Установил в статичных скриптах");
        File.WriteAllText(_filepath, JsonUtility.ToJson(saveData));
        Debug.Log("Стёр данные");
    }

    public void LoadData()
    {
        saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(_filepath));
        SystemGame.Night = saveData.Night;
        Records.Records_List = saveData.Records_List_Opened;
        Archive.records = saveData.Records_List_Closed;
    }
}
