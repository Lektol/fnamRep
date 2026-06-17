using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Archive : MonoBehaviour
{
    public static List<string> records = new List<string>(){"хх-хх-1986 'Д. С.'\nМРАЗИ\nОНИ НАДЕЯТСЯ ОТНЯТЬ У МЕНЯ ВСЁ ИМУЩЕСТВО.Я ПОКАЖУ ИМ, ЧТО ВСЁ ЕЩЁ ЧЕГО-ТО СТОЮ\nЯ СОЗДАМ НОВОГО И АБСОЛЮТНОГО АНИМАТРОНИКА\nТАКОГО\nЧТО ВСЕ ЗАБУДУТ ПРО ЁБАННОГО РЕБЁНКА"
    , 
    "хх-хх-1983 'Член Команды'\nПиццерия приносит стабильный доход, детям нравятся наши роботы.Ну или 'аниматроники',Джейк очень злится, когда я называю их роботами.Да их все называют роботами!На самом деле, у него явные проблемы с агрессией.Это плохо, ведь у него вроде как проблемы с сердцем.Или это не связано я хз.Может, ему как-нибудь сходить к психологу или типа того?",
    "хх-хх-1978 'Д. С.'\nРабота над вторым аниматроником идёт полным ходом.Это будет лиса-пират Фокси.Правда это и близко не моя идея.В прошлый четверг я буквально сидел на лавке в парке, мимо меня пробегал мальчик с криками 'Я ЛИСА, Я ПИРАТ!'.Это ведь отличная идея, будет хорошей мужской версией Мангл.\nНужно будет после примерных чертежей Фокси устранить неисправность в районе её челюсти, дети могут испугаться.",
    "хх-хх-1980 'Член Команды'\nМЫ ОТКРЫЛИСЬ!!! :))\nНаш Салли не смог сам вести эту запись, в этот день он ну ОЧЕНЬ занят, так что поручил мне, хотя я без понятия, что можно написать. Мы очень долго шли к этому дню, и он настал.Я желаю, чтобы наш Джейк Салливан и дальше развивал нашу пиццерию, а ещё поменьше злился, мне чуть обидно за вчера...А так ура!!!!",
    "хх-хх-1985 'Член Команды'\nЯ разочарована, как можно было додуматься до этой тупой игры именно с тем роботом, у которого ОКАЗЫВАЕТСЯ была маленькая неисправность где-то там во рту.Полный пиздец, Джейк сядет.А не сядет - лишится всего имущества.Уж я это устрою\nГосподи, ведь этот мальчик чей-то сын...",
    "хх-хх-1986 'Д. С.'\n'Эннард' почти в полной боевой готовности.Осталось пару штрихов и я верну себе всё, что они у меня отняли.Как же я их всех ненавижу\nВрачи наставляют не продолжать заниматься моим делом.Эти уроды с ними заодно,я уверен.\nОни хотят,чтобы я остался на дне.",
    "хх-хх-1980 'Член Команды'\nНа самом деле он странный тип, на корпоративе он только и затирал про свои железяки.На жалобу Сьюзи про кофемашинку он вообще предложил создать робота, делающего кофе.\nВсе посмеялись, но я заметил эту неловкую паузу на пару секунд.Он все проблемы решает роботами?",
    "хх-хх-1986 'Бывший Член Команды'\nЭтому месту конец, всех уволили и я отправляю свою последнюю запись. Просто так, на прощание. У нас забрали почти всё имущество, они собираются открыть новую пиццерию, странная затея, но да ладно.Наш рыжий просто в ярости, как обычно.",
    "хх-хх-1987 'Бывший Член Команды' \nОн скончался...\nУмер от сердечного приступа, пока работал над очередным проектом. Странно, но его нового робота не обнаружили, похоже, что украли.\nДело ещё расследует Лейтенант Андерсон с Конором"};

    [SerializeField] private Image ButtonImage;
    [SerializeField] private TextMeshProUGUI TextInfo;
    [SerializeField] private AudioSource TextSound;
    private bool CoroutineIsRunning;
    private bool CoroutineIsRunning2;
    [SerializeField] private float MinSec;
    [SerializeField] private float MaxSec;
    private int CountRecords;

    void Start()
    {
        EventManager.ONwin += NewArchives;
    }
    public void NewArchives()
    {
        for(int i = 0; i != CountRecords; i += 1)
        {
            int index = Random.Range(0, records.Count);
            Records.Records_List.Add(records[index]);
            Debug.Log(Records.Records_List[0]);
            records.RemoveAt(index);
        }
    }

    void OnDisable()
    {
        EventManager.ONwin -= NewArchives;
    }

    public void StartCorForBurron()
    {
        StartCoroutine(StartCollectionData());
    }

    public IEnumerator TextGetInfo(string text)
    {
        if(CoroutineIsRunning2 == false)
        {
            CoroutineIsRunning2 = !CoroutineIsRunning2;
            TextInfo.text = text;
            TextSound.Play();
            yield return new WaitForSeconds(5f);
            TextInfo.text = "";
            CoroutineIsRunning2 = !CoroutineIsRunning2;
        }
        
    }

    public IEnumerator StartCollectionData()
    {
        if(CoroutineIsRunning == false)
        {
            CoroutineIsRunning = !CoroutineIsRunning;
            if(records.Count != 0)
            {
                ButtonImage.color = new Color(0,255,0);
                yield return new WaitForSeconds(Random.Range(MinSec, MaxSec));
                CountRecords += 1;
                StartCoroutine(TextGetInfo("Записи собраны!"));
                ButtonImage.color = new Color(255,255,255);
            }
            else
            {
                StartCoroutine(TextGetInfo("Все записи уже собраны!")); 
            }
            CoroutineIsRunning = !CoroutineIsRunning;
        }
        
    }
}
