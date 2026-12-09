using System;
using UnityEngine;
public class RightArrowSpawner : MonoBehaviour
{
    public GameObject rightArrowPrefab;
    public Transform spawnPoint;

    public void SpawnRightArrow()
    {
        Instantiate(rightArrowPrefab, spawnPoint.position, rightArrowPrefab.transform.rotation);
    }
}