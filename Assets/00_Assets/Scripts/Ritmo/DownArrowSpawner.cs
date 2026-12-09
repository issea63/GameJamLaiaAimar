using System;
using UnityEngine;
public class DownArrowSpawner : MonoBehaviour
{
    public GameObject downArrowPrefab;
    public Transform spawnPoint;

    public void SpawnDownArrow()
    {
        Instantiate(downArrowPrefab, spawnPoint.position, downArrowPrefab.transform.rotation);
    }
}