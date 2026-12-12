using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Stable Selection Inventory", order = 1)]
public class StableSelectionInventory : ScriptableObject
{
    public GameObject horseSelectPrefab;
    public string prefabName = "horseSelectPrefab";

    public List<HorseScriptableObject> HorseOption = new List<HorseScriptableObject>();
  


    public int totalNumberOfHorses
    {
        get { return HorseOption.Count; }
    }


}