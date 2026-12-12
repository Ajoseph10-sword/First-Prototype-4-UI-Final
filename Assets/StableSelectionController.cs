
using UnityEngine;
using TMPro;

public class StableSelectionController : MonoBehaviour
{
    [Header("Horse Inventory")]
    public StableSelectionInventory stableInventoryData;

    [Header("UI References")]
    public GameObject content;
    public TMP_Text horseTotal;
    public TMP_Text selectedHorsePosition;
    public PopulateHorseStatMenu populateHorseStats;

    private void Start()
    {
        PopulateStableSelectionOptions();
    }

    private void PopulateStableSelectionOptions()
    {
        if (stableInventoryData == null || content == null)
        {
            Debug.LogError("Stable inventory or content reference is missing.");
            return;
        }

        int totalHorses = stableInventoryData.totalNumberOfHorses;

        horseTotal.text = totalHorses.ToString();

        for (int i = 0; i < totalHorses; i++)
        {
            // Create a new horse selection entry inside the Content GameObject in hierarchy
            GameObject currentEntity = Instantiate(
                stableInventoryData.horseSelectPrefab,
                content.transform
            );

            currentEntity.name = stableInventoryData.prefabName + (i + 1);

            // Get the script attached to the instantiated prefab
            HorseSelectionOption horseOption =
                currentEntity.GetComponent<HorseSelectionOption>();

            // Assign the horse data and UI references
            horseOption.Initialize(
                stableInventoryData.HorseOption[i],
                i,
                populateHorseStats,
                selectedHorsePosition,
                totalHorses
            );
        }

        // Automatically display the first horse when the menu opens
        if (content.transform.childCount > 0)
        {
            content.transform.GetChild(0)
                .GetComponent<HorseSelectionOption>()
                .PopulateHorseStatMenuOnClick();
        }
    }
}
