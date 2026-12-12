using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Horse", order = 2)]

public class HorseScriptableObject : ScriptableObject
{
    public string horseName;
    public string status;
    public Sprite horsePortrait;


    public int Level;
    public int strength;
    public int speed;
    public int stamina;
    public int Difficulty;
    public string temperament;
    public int num;
  
}
