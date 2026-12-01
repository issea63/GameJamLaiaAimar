using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class DungeonCreator : MonoBehaviour
{
    public int dungeonWidth, dungeonLength;
    public int roomWidthMin, roomLengthMin;
    public int maxIterations;
    public int corridorWidth;
    public Material material;
    [Range(0.0f, 0.3f)]
    public float roomBottomCornerModifier;
    [Range(0.7f, 1.0f)]
    public float roomTopCornerMidifier;
    [Range(0, 2)]
    public int roomOffset;
    [FormerlySerializedAs("wallHorizontal")]
    public GameObject wallPrefab;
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
    // Start is called before the first frame update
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
        for (int i = 0; i < listOfRooms.Count; i++)
        {
            if (listOfRooms[i] is RoomNode)
            {
                roomAreas.Add(new RectInt(
                    listOfRooms[i].BottomLeftAreaCorner,
                    listOfRooms[i].TopRightAreaCorner - listOfRooms[i].BottomLeftAreaCorner));
            }

            CreateMesh(listOfRooms[i].BottomLeftAreaCorner, listOfRooms[i].TopRightAreaCorner);
        }
        CreateWalls(wallParent);
        CreateDungeonObjects();
    }

    private void CreateDungeonObjects()
    {
        GameObject objectParent = new GameObject("DungeonObjects");
        objectParent.transform.parent = transform;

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

    private void CreateElevator(GameObject elevatorPrefab, RectInt room, string objectName,
        Transform parent, HashSet<Vector2Int> occupiedPositions)
    {
        if (elevatorPrefab == null)
        {
            Debug.LogWarning($"No se ha asignado el prefab de {objectName} en DungeonCreator.");
            return;
        }

        Vector2Int position = new Vector2Int(room.x + room.width / 2, room.y + room.height / 2);
        GameObject elevator = Instantiate(elevatorPrefab, new Vector3(position.x, 0f, position.y),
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

    private void CreateMesh(Vector2 bottomLeftCorner, Vector2 topRightCorner)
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

        GameObject dungeonFloor = new GameObject("Mesh" + bottomLeftCorner, typeof(MeshFilter), typeof(MeshRenderer));

        dungeonFloor.transform.position = Vector3.zero;
        dungeonFloor.transform.localScale = Vector3.one;
        dungeonFloor.GetComponent<MeshFilter>().mesh = mesh;
        dungeonFloor.GetComponent<MeshRenderer>().material = material;
        dungeonFloor.transform.parent = transform;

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