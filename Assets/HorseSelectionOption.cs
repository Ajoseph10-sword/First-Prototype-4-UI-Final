
using UnityEngine;
using TMPro;

public class HorseSelectionOption : MonoBehaviour
{
    [Header("Horse Information")]
    public TMP_Text horseName_Text;
    public TMP_Text horseName_Status;

    private HorseScriptableObject horseSO;
    private int horseIndex;
    private int totalHorses;

    private PopulateHorseStatMenu populateHorseStatMenu;
    private TMP_Text selectedHorsePosition;

    // Called by StableSelectionController when this prefab is created
    public void Initialize(
        HorseScriptableObject horseData,
        int index,
        PopulateHorseStatMenu statMenu,
        TMP_Text positionText,
        int total
    )
    {
        horseSO = horseData;
        horseIndex = index;
        populateHorseStatMenu = statMenu;
        selectedHorsePosition = positionText;
        totalHorses = total;

        // Populate the selection entry.
        horseName_Text.text = horseSO.horseName;
        horseName_Status.text = horseSO.status;
    }

    // Connect this method to the prefab's Button OnClick event
    public void PopulateHorseStatMenuOnClick()
    {
        if (horseSO == null || populateHorseStatMenu == null)
        {
            Debug.LogWarning("Horse data or stats menu reference is missing.");
            return;
        }

        // Update the right-side stats menu.
        populateHorseStatMenu.DisplayHorse(horseSO);

        // Update the selected horse position.
        if (selectedHorsePosition != null)
        {
            selectedHorsePosition.text =
                (horseIndex + 1) + " / " + totalHorses;
        }
    }
}
