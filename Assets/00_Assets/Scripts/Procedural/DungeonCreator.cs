using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using Unity.AI.Navigation;

public class DungeonCreator : MonoBehaviour
{
    public int dungeonWidth, dungeonLength;
    public int roomWidthMin, roomLengthMin;
    public int maxIterations;
    public int corridorWidth;
    [Header("Enemies")]
    public List<GameObject> enemyPrefabs = new List<GameObject>();
    [Min(0)]
    public int numberOfEnemies = 5;
    [Min(0)]
    public int enemiesPerLevel = 2;
    [Min(0)]
    public int enemiesMargin = 2;
    [Min(2)]
    public int patrolPointsPerEnemy = 3;
    [Min(0.1f)]
    public float patrolPointsMinDistance = 3f;
    public NavMeshSurface navMeshSurface;
    [FormerlySerializedAs("material")]
    public Material floorMaterial;
    public Material ceilingMaterial;
    [Min(0.1f)]
    public float ceilingHeight = 3f;
    [Range(0.0f, 0.3f)]
    public float roomBottomCornerModifier;
    [Range(0.7f, 1.0f)]
    public float roomTopCornerMidifier;
    [Range(0, 2)]
    public int roomOffset;
    [FormerlySerializedAs("wallHorizontal")]
    public GameObject wallPrefab;
    [Min(0.01f)]
    public float wallScale = 0.33333f;
    public GameObject columnPrefab;
    [Header("Column Offsets")]
    public Vector2 bottomLeftColumnOffset = new Vector2(0.05f, 0.05f);
    public Vector2 bottomRightColumnOffset = new Vector2(0.05f, 0.05f);
    public Vector2 topLeftColumnOffset = new Vector2(0.05f, 0f);
    public Vector2 topRightColumnOffset = new Vector2(0.05f, 0);
    [Header("Elevators")]
    public GameObject ascensorInicial;
    public GameObject ascensorSalida;
    [Header("Props")]
    public List<GameObject> props = new List<GameObject>();
    [Min(0)]
    public int numberOfProps = 10;
    [Min(0)]
    public int propsMargin = 1;

    List<Vector3Int> possibleDoorVerticalPosition;
    List<Vector3Int> possibleDoorHorizontalPosition;
    List<Vector3Int> possibleWallHorizontalPosition;
    List<Vector3Int> possibleWallVerticalPosition;
    List<RectInt> roomAreas;
    HashSet<Vector2Int> columnPositions;
    Transform ceilingParent;
    Transform columnParent;
    Transform patrolPointParent;
    Transform dungeonObjectsParent;
    void Start()
    {
        CreateDungeon();
    }

    public void CreateDungeon()
    {
        DestroyAllChildren();
        DungeonGenerator generator = new DungeonGenerator(dungeonWidth, dungeonLength);
        var listOfRooms = generator.CalculateDungeon(maxIterations,
            roomWidthMin,
            roomLengthMin,
            roomBottomCornerModifier,
            roomTopCornerMidifier,
            roomOffset,
            corridorWidth);
        GameObject wallParent = new GameObject("WallParent");
        wallParent.transform.parent = transform;
        possibleDoorVerticalPosition = new List<Vector3Int>();
        possibleDoorHorizontalPosition = new List<Vector3Int>();
        possibleWallHorizontalPosition = new List<Vector3Int>();
        possibleWallVerticalPosition = new List<Vector3Int>();
        roomAreas = new List<RectInt>();
        columnPositions = new HashSet<Vector2Int>();

        GameObject ceilingParentObject = new GameObject("CeilingParent");
        ceilingParentObject.transform.parent = transform;
        ceilingParent = ceilingParentObject.transform;

        GameObject columnParentObject = new GameObject("ColumnParent");
        columnParentObject.transform.parent = transform;
        columnParent = columnParentObject.transform;

        for (int i = 0; i < listOfRooms.Count; i++)
        {
            if (listOfRooms[i] is RoomNode)
            {
                roomAreas.Add(new RectInt(
                    listOfRooms[i].BottomLeftAreaCorner,
                    listOfRooms[i].TopRightAreaCorner - listOfRooms[i].BottomLeftAreaCorner));
            }

            CreateMesh(listOfRooms[i].BottomLeftAreaCorner, listOfRooms[i].TopRightAreaCorner,
                listOfRooms[i] is CorridorNode);
        }
        CreateWalls(wallParent);
        CreateDungeonObjects();
        BakeNavMeshAndCreateEnemies();
    }

    private void CreateDungeonObjects()
    {
        GameObject objectParent = new GameObject("DungeonObjects");
        objectParent.transform.parent = transform;
        dungeonObjectsParent = objectParent.transform;

        if (roomAreas.Count == 0)
        {
            Debug.LogWarning("No se encontraron salas para colocar los objetos del dungeon.");
            return;
        }

        RectInt initialRoom = roomAreas[0];
        RectInt exitRoom = roomAreas[roomAreas.Count - 1];
        HashSet<Vector2Int> occupiedPositions = new HashSet<Vector2Int>();

        CreateElevator(ascensorInicial, initialRoom, "AscensorInicial", objectParent.transform, occupiedPositions);
        CreateElevator(ascensorSalida, exitRoom, "AscensorSalida", objectParent.transform, occupiedPositions);
        CreateProps(objectParent.transform, occupiedPositions, initialRoom, exitRoom);

        PlacePlayerAtInitialElevator(objectParent.transform);
    }

    private void BakeNavMeshAndCreateEnemies()
    {
        if (navMeshSurface == null)
        {
            navMeshSurface = GetComponent<NavMeshSurface>();
            if (navMeshSurface == null)
            {
                navMeshSurface = gameObject.AddComponent<NavMeshSurface>();
                navMeshSurface.collectObjects = CollectObjects.Children;
            }
        }

        if (navMeshSurface.transform == transform)
        {
            navMeshSurface.collectObjects = CollectObjects.Children;
        }
        else
        {
            navMeshSurface.collectObjects = CollectObjects.All;
        }

        navMeshSurface.layerMask = ~0;
        navMeshSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;

        List<MeshCollider> disabledMeshColliders = DisableDungeonObjectMeshColliders();
        navMeshSurface.BuildNavMesh();
        RestoreMeshColliders(disabledMeshColliders);
        CreateEnemies();
    }

    private List<MeshCollider> DisableDungeonObjectMeshColliders()
    {
        List<MeshCollider> disabledMeshColliders = new List<MeshCollider>();
        if (dungeonObjectsParent == null)
        {
            return disabledMeshColliders;
        }

        foreach (MeshCollider meshCollider in dungeonObjectsParent.GetComponentsInChildren<MeshCollider>(true))
        {
            if (!meshCollider.enabled)
            {
                continue;
            }

            meshCollider.enabled = false;
            disabledMeshColliders.Add(meshCollider);
        }

        return disabledMeshColliders;
    }

    private void RestoreMeshColliders(List<MeshCollider> meshColliders)
    {
        foreach (MeshCollider meshCollider in meshColliders)
        {
            if (meshCollider != null)
            {
                meshCollider.enabled = true;
            }
        }
    }

    private void CreateEnemies()
    {
        if (enemyPrefabs == null || enemyPrefabs.Count == 0 || numberOfEnemies <= 0 || roomAreas.Count <= 2)
        {
            return;
        }

        List<GameObject> validPrefabs = enemyPrefabs.FindAll(prefab => prefab != null);
        if (validPrefabs.Count == 0)
        {
            Debug.LogWarning("No se han asignado prefabs de enemigos en DungeonCreator.");
            return;
        }

        GameObject selectedPrefab = validPrefabs[UnityEngine.Random.Range(0, validPrefabs.Count)];
        GameObject enemyParent = new GameObject("Enemies");
        enemyParent.transform.parent = transform;
        GameObject patrolPointParentObject = new GameObject("PatrolPoints");
        patrolPointParentObject.transform.parent = transform;
        patrolPointParent = patrolPointParentObject.transform;

        int currentLevel = SceneLoadStats.Instance != null ? SceneLoadStats.Instance.currentLevel : 0;
        int enemiesToCreate = numberOfEnemies + currentLevel * enemiesPerLevel;
        HashSet<Vector2Int> occupiedPositions = new HashSet<Vector2Int>();
        int createdEnemies = 0;
        int attempts = 0;
        int maxAttempts = enemiesToCreate * 30;

        while (createdEnemies < enemiesToCreate && attempts < maxAttempts)
        {
            attempts++;
            RectInt room = roomAreas[UnityEngine.Random.Range(1, roomAreas.Count - 1)];
            int minX = room.xMin + enemiesMargin;
            int maxX = room.xMax - enemiesMargin;
            int minZ = room.yMin + enemiesMargin;
            int maxZ = room.yMax - enemiesMargin;

            if (minX >= maxX || minZ >= maxZ)
            {
                continue;
            }

            Vector3 candidate = new Vector3(
                UnityEngine.Random.Range(minX, maxX),
                0f,
                UnityEngine.Random.Range(minZ, maxZ));

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                continue;
            }

            Vector2Int occupiedPosition = Vector2Int.RoundToInt(new Vector2(hit.position.x, hit.position.z));
            if (!occupiedPositions.Add(occupiedPosition))
            {
                continue;
            }

            GameObject enemy = Instantiate(selectedPrefab, hit.position,
                selectedPrefab.transform.rotation, enemyParent.transform);
            enemy.name = $"Enemy_{createdEnemies + 1}";

            EnemyController enemyController = enemy.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                enemyController.patrolPoints = CreatePatrolPoints(
                    room, createdEnemies + 1, patrolPointParent);
            }

            createdEnemies++;
        }
    }

    private Transform[] CreatePatrolPoints(RectInt room, int enemyNumber, Transform parent)
    {
        List<Transform> patrolPoints = new List<Transform>();
        int targetPatrolPoints = Mathf.Max(2, patrolPointsPerEnemy);
        float minDistanceSquared = patrolPointsMinDistance * patrolPointsMinDistance;
        int minX = room.xMin + enemiesMargin;
        int maxX = room.xMax - enemiesMargin;
        int minZ = room.yMin + enemiesMargin;
        int maxZ = room.yMax - enemiesMargin;
        int attempts = 0;
        int maxAttempts = targetPatrolPoints * 50;

        while (patrolPoints.Count < targetPatrolPoints && attempts < maxAttempts)
        {
            attempts++;
            Vector3 candidate = new Vector3(
                UnityEngine.Random.Range(minX, maxX),
                0f,
                UnityEngine.Random.Range(minZ, maxZ));

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                continue;
            }

            bool isTooClose = false;
            foreach (Transform existingPatrolPoint in patrolPoints)
            {
                if ((hit.position - existingPatrolPoint.position).sqrMagnitude < minDistanceSquared)
                {
                    isTooClose = true;
                    break;
                }
            }

            if (isTooClose)
            {
                continue;
            }

            GameObject patrolPoint = new GameObject(
                $"Enemy_{enemyNumber}_PatrolPoint_{patrolPoints.Count + 1}");
            patrolPoint.transform.SetParent(parent);
            patrolPoint.transform.position = hit.position;
            patrolPoints.Add(patrolPoint.transform);
        }

        if (patrolPoints.Count < 2)
        {
            int fallbackAttempts = 0;
            int maxFallbackAttempts = 100;

            while (patrolPoints.Count < 2 && fallbackAttempts < maxFallbackAttempts)
            {
                fallbackAttempts++;
                Vector3 candidate = new Vector3(
                    UnityEngine.Random.Range(minX, maxX),
                    0f,
                    UnityEngine.Random.Range(minZ, maxZ));

                if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                {
                    continue;
                }

                bool isTooClose = false;
                foreach (Transform existingPatrolPoint in patrolPoints)
                {
                    if ((hit.position - existingPatrolPoint.position).sqrMagnitude < minDistanceSquared)
                    {
                        isTooClose = true;
                        break;
                    }
                }

                if (isTooClose)
                {
                    continue;
                }

                GameObject patrolPoint = new GameObject(
                    $"Enemy_{enemyNumber}_PatrolPoint_{patrolPoints.Count + 1}");
                patrolPoint.transform.SetParent(parent);
                patrolPoint.transform.position = hit.position;
                patrolPoints.Add(patrolPoint.transform);
            }
        }

        return patrolPoints.ToArray();
    }

    private void CreateElevator(GameObject elevatorPrefab, RectInt room, string objectName,
        Transform parent, HashSet<Vector2Int> occupiedPositions)
    {
        if (elevatorPrefab == null)
        {
            Debug.LogWarning($"No se ha asignado el prefab de {objectName} en DungeonCreator.");
            return;
        }

        Vector2Int position = new Vector2Int(room.x + room.width / 2, room.y + room.height / 2);
        GameObject elevator = Instantiate(elevatorPrefab, new Vector3(position.x, 0.01f, position.y),
            elevatorPrefab.transform.rotation, parent);
        elevator.name = objectName;
        occupiedPositions.Add(position);
    }

    private void CreateProps(Transform parent, HashSet<Vector2Int> occupiedPositions,
        RectInt initialRoom, RectInt exitRoom)
    {
        if (props == null || props.Count == 0 || numberOfProps <= 0)
        {
            return;
        }

        List<RectInt> availableRooms = new List<RectInt>();
        foreach (RectInt room in roomAreas)
        {
            if (room != initialRoom && room != exitRoom)
            {
                availableRooms.Add(room);
            }
        }

        if (availableRooms.Count == 0)
        {
            availableRooms.AddRange(roomAreas);
        }

        int createdProps = 0;
        int attempts = 0;
        int maxAttempts = numberOfProps * 20;
        while (createdProps < numberOfProps && attempts < maxAttempts)
        {
            attempts++;
            RectInt room = availableRooms[UnityEngine.Random.Range(0, availableRooms.Count)];
            int minX = room.xMin + propsMargin;
            int maxX = room.xMax - propsMargin;
            int minZ = room.yMin + propsMargin;
            int maxZ = room.yMax - propsMargin;

            if (minX >= maxX || minZ >= maxZ)
            {
                continue;
            }

            Vector2Int position = new Vector2Int(
                UnityEngine.Random.Range(minX, maxX),
                UnityEngine.Random.Range(minZ, maxZ));
            if (!occupiedPositions.Add(position))
            {
                continue;
            }

            GameObject propPrefab = props[UnityEngine.Random.Range(0, props.Count)];
            if (propPrefab == null)
            {
                occupiedPositions.Remove(position);
                continue;
            }

            GameObject prop = Instantiate(propPrefab, new Vector3(position.x, 0f, position.y),
                propPrefab.transform.rotation, parent);
            prop.name = $"Prop_{createdProps + 1}";
            createdProps++;
        }
    }

    private void PlacePlayerAtInitialElevator(Transform parent)
    {
        if (ascensorInicial == null)
        {
            return;
        }

        PlayerController player = FindAnyObjectByType<PlayerController>();
        Transform spawnEnter = null;
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == "SpawnEnter")
            {
                spawnEnter = child;
                break;
            }
        }

        if (player != null && spawnEnter != null)
        {
            player.transform.SetPositionAndRotation(spawnEnter.position, spawnEnter.rotation);
        }
    }

    private void CreateWalls(GameObject wallParent)
    {
        foreach (var wallPosition in possibleWallHorizontalPosition)
        {
            CreateWall(wallParent, wallPosition, true);
        }
        foreach (var wallPosition in possibleWallVerticalPosition)
        {
            CreateWall(wallParent, wallPosition, false);
        }
    }

    private void CreateWall(GameObject wallParent, Vector3Int wallPosition, bool horizontalWall)
    {
        Quaternion rotation = horizontalWall ? Quaternion.Euler(0f, -90f, 0f) : Quaternion.identity;
        GameObject wall = Instantiate(wallPrefab, wallPosition, rotation, wallParent.transform);
        wall.transform.localScale = Vector3.one * wallScale;
        Renderer[] renderers = wall.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            return;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        Vector3 targetCenter = horizontalWall
            ? new Vector3(wallPosition.x + 0.5f, bounds.center.y, wallPosition.z)
            : new Vector3(wallPosition.x, bounds.center.y, wallPosition.z + 0.5f);
        wall.transform.position += targetCenter - bounds.center;
    }

    private void CreateMesh(Vector2 bottomLeftCorner, Vector2 topRightCorner, bool isCorridor)
    {
        Vector3 bottomLeftV = new Vector3(bottomLeftCorner.x, 0, bottomLeftCorner.y);
        Vector3 bottomRightV = new Vector3(topRightCorner.x, 0, bottomLeftCorner.y);
        Vector3 topLeftV = new Vector3(bottomLeftCorner.x, 0, topRightCorner.y);
        Vector3 topRightV = new Vector3(topRightCorner.x, 0, topRightCorner.y);

        Vector3[] vertices = new Vector3[]
        {
            topLeftV,
            topRightV,
            bottomLeftV,
            bottomRightV
        };

        Vector2[] uvs = new Vector2[vertices.Length];
        for (int i = 0; i < uvs.Length; i++)
        {
            uvs[i] = new Vector2(vertices[i].x, vertices[i].z);
        }

        int[] triangles = new int[]
        {
            0,
            1,
            2,
            2,
            1,
            3
        };
        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;

        GameObject dungeonFloor = new GameObject("Mesh" + bottomLeftCorner,
            typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider));

        dungeonFloor.transform.position = Vector3.zero;
        dungeonFloor.transform.localScale = Vector3.one;
        dungeonFloor.GetComponent<MeshFilter>().mesh = mesh;
        BoxCollider floorCollider = dungeonFloor.GetComponent<BoxCollider>();
        floorCollider.center = new Vector3(
            bottomLeftCorner.x + (topRightCorner.x - bottomLeftCorner.x) * 0.5f,
            -0.1f,
            bottomLeftCorner.y + (topRightCorner.y - bottomLeftCorner.y) * 0.5f);
        floorCollider.size = new Vector3(
            topRightCorner.x - bottomLeftCorner.x,
            0.2f,
            topRightCorner.y - bottomLeftCorner.y);
        dungeonFloor.GetComponent<MeshRenderer>().material = floorMaterial;
        dungeonFloor.transform.parent = transform;
        dungeonFloor.layer = LayerMask.NameToLayer("Ground");

        CreateCeiling(bottomLeftCorner, topRightCorner);
        if (isCorridor)
        {
            CreateColumns(bottomLeftCorner, topRightCorner);
        }

        for (int row = (int)bottomLeftV.x; row < (int)bottomRightV.x; row++)
        {
            var wallPosition = new Vector3(row, 0, bottomLeftV.z);
            AddWallPositionToList(wallPosition, possibleWallHorizontalPosition, possibleDoorHorizontalPosition);
        }
        for (int row = (int)topLeftV.x; row < (int)topRightCorner.x; row++)
        {
            var wallPosition = new Vector3(row, 0, topRightV.z);
            AddWallPositionToList(wallPosition, possibleWallHorizontalPosition, possibleDoorHorizontalPosition);
        }
        for (int col = (int)bottomLeftV.z; col < (int)topLeftV.z; col++)
        {
            var wallPosition = new Vector3(bottomLeftV.x, 0, col);
            AddWallPositionToList(wallPosition, possibleWallVerticalPosition, possibleDoorVerticalPosition);
        }
        for (int col = (int)bottomRightV.z; col < (int)topRightV.z; col++)
        {
            var wallPosition = new Vector3(bottomRightV.x, 0, col);
            AddWallPositionToList(wallPosition, possibleWallVerticalPosition, possibleDoorVerticalPosition);
        }
    }

    private void CreateCeiling(Vector2 bottomLeftCorner, Vector2 topRightCorner)
    {
        if (ceilingMaterial == null)
        {
            return;
        }

        Vector3[] vertices = new Vector3[]
        {
            new Vector3(bottomLeftCorner.x, ceilingHeight, bottomLeftCorner.y),
            new Vector3(bottomLeftCorner.x, ceilingHeight, topRightCorner.y),
            new Vector3(topRightCorner.x, ceilingHeight, bottomLeftCorner.y),
            new Vector3(topRightCorner.x, ceilingHeight, topRightCorner.y)
        };

        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.uv = new Vector2[]
        {
            new Vector2(bottomLeftCorner.x, bottomLeftCorner.y),
            new Vector2(bottomLeftCorner.x, topRightCorner.y),
            new Vector2(topRightCorner.x, bottomLeftCorner.y),
            new Vector2(topRightCorner.x, topRightCorner.y)
        };
        mesh.triangles = new[] { 0, 2, 1, 2, 3, 1 };

        GameObject ceiling = new GameObject("Ceiling" + bottomLeftCorner,
            typeof(MeshFilter), typeof(MeshRenderer));
        ceiling.GetComponent<MeshFilter>().mesh = mesh;
        ceiling.GetComponent<MeshRenderer>().material = ceilingMaterial;
        ceiling.transform.parent = ceilingParent;
    }

    private void CreateColumns(Vector2 bottomLeftCorner, Vector2 topRightCorner)
    {
        if (columnPrefab == null)
        {
            return;
        }

        Vector2Int[] cornerKeys = new Vector2Int[]
        {
            Vector2Int.RoundToInt(bottomLeftCorner),
            new Vector2Int(Mathf.RoundToInt(topRightCorner.x), Mathf.RoundToInt(bottomLeftCorner.y)),
            new Vector2Int(Mathf.RoundToInt(bottomLeftCorner.x), Mathf.RoundToInt(topRightCorner.y)),
            Vector2Int.RoundToInt(topRightCorner)
        };

        Vector3[] columnPositionsToCreate = new Vector3[]
        {
            new Vector3(bottomLeftCorner.x + bottomLeftColumnOffset.x, 0f,
                bottomLeftCorner.y + bottomLeftColumnOffset.y),
            new Vector3(topRightCorner.x + bottomRightColumnOffset.x, 0f,
                bottomLeftCorner.y + bottomRightColumnOffset.y),
            new Vector3(bottomLeftCorner.x + topLeftColumnOffset.x, 0f,
                topRightCorner.y + topLeftColumnOffset.y),
            new Vector3(topRightCorner.x + topRightColumnOffset.x, 0f,
                topRightCorner.y + topRightColumnOffset.y)
        };

        for (int i = 0; i < cornerKeys.Length; i++)
        {
            Vector2Int corner = cornerKeys[i];
            if (!columnPositions.Add(corner))
            {
                continue;
            }

            GameObject column = Instantiate(columnPrefab,
                columnPositionsToCreate[i], columnPrefab.transform.rotation, columnParent);
            column.name = $"Column_{corner.x}_{corner.y}";
        }
    }

    private void AddWallPositionToList(Vector3 wallPosition, List<Vector3Int> wallList, List<Vector3Int> doorList)
    {
        Vector3Int point = Vector3Int.CeilToInt(wallPosition);
        if (wallList.Contains(point))
        {
            doorList.Add(point);
            wallList.Remove(point);
        }
        else
        {
            wallList.Add(point);
        }
    }

    private void DestroyAllChildren()
    {
        while (transform.childCount != 0)
        {
            foreach (Transform item in transform)
            {
                DestroyImmediate(item.gameObject);
            }
        }
    }
}