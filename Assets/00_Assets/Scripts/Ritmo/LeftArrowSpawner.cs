using System;
using UnityEngine;
public class LeftArrowSpawner : MonoBehaviour
{
    public GameObject leftArrowPrefab;
    public Transform spawnPoint;

    public void SpawnLeftArrow()
    {
        Instantiate(leftArrowPrefab, spawnPoint.position, leftArrowPrefab.transform.rotation);
    }
}