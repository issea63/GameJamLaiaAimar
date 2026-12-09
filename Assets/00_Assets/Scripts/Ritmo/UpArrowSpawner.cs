using System;
using UnityEngine;

public class UpArrowSpawner : MonoBehaviour
{
    public GameObject upArrowPrefab;
    public Transform spawnPoint;

    public void SpawnUpArrow()
    {
        Instantiate(upArrowPrefab, spawnPoint.position, upArrowPrefab.transform.rotation);
    }
}