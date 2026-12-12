using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopulateHorseList : MonoBehaviour
{
    // The GameObject to instantiate.
    private GameObject horseSelectionObjectToSpawn;

    // An instance of the stable inventory ScriptableObject
    public StableSelectionInventory stableInventoryData;

    // This will be appended to the name of the created entities and increment when each is created.
    int instanceNumber = 1;

    void Start()
    {
       // SpawnSelectionOptions();
    }
    /*
    void SpawnSelectionOptions()
    {
        int currentSpawnPointIndex = 0;

        for (int i = 0; i < stableInventoryData.totalNumberOfHorses; i++)
        {
            // Creates an instance of the prefab at the current spawn point.
            GameObject currentEntity = Instantiate(entityToSpawn, spawnManagerValues.spawnPoints[currentSpawnPointIndex], Quaternion.identity);

            // Sets the name of the instantiated entity to be the string defined in the ScriptableObject and then appends it with a unique number. 
            currentEntity.name = spawnManagerValues.prefabName + instanceNumber;

            // Moves to the next spawn point index. If it goes out of range, it wraps back to the start.
            currentSpawnPointIndex = (currentSpawnPointIndex + 1) % spawnManagerValues.spawnPoints.Length;

            instanceNumber++;
        }
    }*/
}
