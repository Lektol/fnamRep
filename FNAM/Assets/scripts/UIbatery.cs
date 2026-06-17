using UnityEngine.UI;
using UnityEngine;

public class UIbatery : MonoBehaviour
{
    [SerializeField] private Image[] bateryLevels;
    private float aOld;
    public void CheckLevels(float energy)
    {
        if(energy < 25)
        {
            ChangeProzrachnost(energy, 0);
        }
        else if(energy < 50)
        {
            ChangeProzrachnost(energy, 1);
        }
        else if(energy < 75)
        {
            ChangeProzrachnost(energy, 2);
        }
        else if(energy <= 100)
        {
            ChangeProzrachnost(energy, 3);
        }
    }

    void ChangeProzrachnost(float energy, int index)
    {
        float a = 100 - energy;
        if(aOld != a) //Эта хуйня из-за того, что целая часть энергии может при нескольких вычитаниях оставать одной и кратной 5
        {
            if(a % 5 == 0 && a != 0)
            {
                Debug.Log("Оп снимаем нахуй");
                aOld = a;
                Color color = bateryLevels[index].color;
                color.a -= 0.2f;
                bateryLevels[index].color = color;
            }
        }
        
    }
}
