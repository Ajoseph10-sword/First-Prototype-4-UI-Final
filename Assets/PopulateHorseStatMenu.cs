
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PopulateHorseStatMenu : MonoBehaviour
{
    [Header("Horse Information")]
    public TMP_Text horseNameStat;
    public TMP_Text temperamentStat;
    public TMP_Text bondValueNumber;
    public Image horsePortrait;
    public Image bondCircleGauge;

    [Header("Stat Star Containers")]
    public GameObject strength_parentOfStarList;
    public GameObject speed_parentOfStarList;
    public GameObject stamina_parentOfStarList;
    public GameObject pull_parentOfStarList;

    private List<GameObject> strengthStars;
    private List<GameObject> speedStars;
    private List<GameObject> staminaStars;
    private List<GameObject> pullStars;

    private void Awake()
    {
        // Collect the star objects when the menu initializes.
        strengthStars = GetAllStars(strength_parentOfStarList);
        speedStars = GetAllStars(speed_parentOfStarList);
        staminaStars = GetAllStars(stamina_parentOfStarList);
        pullStars = GetAllStars(pull_parentOfStarList);
    }

    private List<GameObject> GetAllStars(GameObject parent)
    {
        List<GameObject> starList = new List<GameObject>();

        if (parent == null)
            return starList;

        // Only collect direct children, not the parent itself.
        foreach (Transform child in parent.transform)
        {
            starList.Add(child.gameObject);
        }

        return starList;
    }

    public void DisplayHorse(HorseScriptableObject horse)
    {
        if (horse == null)
            return;

        // Basic horse information.
        horseNameStat.text = horse.horseName;
        temperamentStat.text = horse.temperament;
        horsePortrait.sprite = horse.horsePortrait;

        // Bond information.
        bondValueNumber.text = horse.bond >= 100 ? "MAX" : horse.bond.ToString();

        bondCircleGauge.fillAmount = Mathf.Clamp01(horse.bond / 100f);

        // Horse statistics.
        UpdateStars(horse.strength, strengthStars);
        UpdateStars(horse.speed, speedStars);
        UpdateStars(horse.stamina, staminaStars);
        UpdateStars(horse.pull, pullStars);
    }

    private void UpdateStars(int statValue, List<GameObject> starList)
    {
        // Clamp the stat to the available number of stars.
        int filledStars = Mathf.Clamp(statValue, 0, starList.Count);

        for (int i = 0; i < starList.Count; i++)
        {
            starList[i].SetActive(i < filledStars);
        }
    }
}
