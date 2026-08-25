using Assets.Scripts;
using UnityEngine;
using UnityEngine.Tilemaps;

public class AgentMovement : MonoBehaviour
{
    public FireManager fireManager;

    public SimulationManager simulationManager;

    public float moveSpeed = 5f;

    public Tilemap exitTilemap;
    public Tilemap wallTilemap;
    public Tilemap floorTilemap;

    public Tilemap stairsTilemapFirst;
    public Tilemap stairsTilemapSecond;
    public Tilemap stairsTilemapThird;

    public Tilemap BlockedFloor1;
    public Tilemap BlockedFloor2;
    public Tilemap BlockedFloor3;
    public Tilemap BlockedFloor4;

    private bool isMoving;
    private bool canUseStairs = true;

    [SerializeField]
    private int currentFloor;

    // STAIRS DESTINATION CELLS
    private Vector3Int stairsF1ToF2 = new Vector3Int(6, -5, 0);
    private Vector3Int stairsF2ToF1 = new Vector3Int(6, -2, 0);

    private Vector3Int stairsF2ToF3 = new Vector3Int(6, 6, 0);
    private Vector3Int stairsF3ToF2 = new Vector3Int(6, 9, 0);

    private Vector3Int stairsF3ToF4 = new Vector3Int(6, 17, 0);
    private Vector3Int stairsF4ToF3 = new Vector3Int(6, 20, 0);

    private Vector3Int currentCell;
    private Vector3 targetPosition;
    private int wallCollisionCount;
    private int blockedFloorCollisionCount;

    private void Start()
    {
        currentCell =
            floorTilemap.WorldToCell(transform.position);

        DetermineCurrentFloor();

        transform.position =
            floorTilemap.GetCellCenterWorld(currentCell);

        targetPosition = transform.position;
    }

    private void Update()
    {
        HandleInput();
        MoveAgent();
        CheckStairs();
        CheckDeath();
        CheckExit();
    }

    private void HandleInput()
    {
        if (Input.GetKey(KeyCode.W))
            TryMove(MoveDirection.Up);

        else if (Input.GetKey(KeyCode.S))
            TryMove(MoveDirection.Down);

        else if (Input.GetKey(KeyCode.A))
            TryMove(MoveDirection.Left);

        else if (Input.GetKey(KeyCode.D))
            TryMove(MoveDirection.Right);
    }

    private void MoveAgent()
    {
        if (!isMoving)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            transform.position = targetPosition;
            isMoving = false;
        }
    }

    private void CheckStairs()
    {
        bool onAnyStairs =
    stairsTilemapFirst.HasTile(
        stairsTilemapFirst.WorldToCell(transform.position))
    ||
    stairsTilemapSecond.HasTile(
        stairsTilemapSecond.WorldToCell(transform.position))
    ||
    stairsTilemapThird.HasTile(
        stairsTilemapThird.WorldToCell(transform.position));

        if (!onAnyStairs)
        {
            canUseStairs = true;
        }
        if (!canUseStairs)
            return;

        Vector3Int stairsCellFirst =
            stairsTilemapFirst.WorldToCell(transform.position);

        Vector3Int stairsCellSecond =
            stairsTilemapSecond.WorldToCell(transform.position);

        Vector3Int stairsCellThird =
            stairsTilemapThird.WorldToCell(transform.position);

        // FLOOR 1 <-> FLOOR 2
        if (stairsTilemapFirst.HasTile(stairsCellFirst))
        {
            canUseStairs = false;

            if (currentFloor == 1)
            {
                currentFloor = 2;
                // EXIT POSITION
                currentCell = stairsF2ToF1 + Vector3Int.up;
            }
            else if (currentFloor == 2)
            {
                currentFloor = 1;
                // EXIT POSITION
                currentCell = stairsF1ToF2 + Vector3Int.down;
            }

            TeleportToCurrentCell();
        }

        // FLOOR 2 <-> FLOOR 3
        else if (stairsTilemapSecond.HasTile(stairsCellSecond))
        {
            canUseStairs = false;

            if (currentFloor == 2)
            {
                currentFloor = 3;

                // EXIT POSITION
                currentCell = stairsF3ToF2 + Vector3Int.up;
            }
            else if (currentFloor == 3)
            {
                currentFloor = 2;

                // EXIT POSITION 
                currentCell = stairsF2ToF3 + Vector3Int.down;
            }

            TeleportToCurrentCell();
        }

        // FLOOR 3 <-> FLOOR 4
        else if (stairsTilemapThird.HasTile(stairsCellThird))
        {
            canUseStairs = false;

            if (currentFloor == 3)
            {
                currentFloor = 4;

                // EXIT POSITION
                currentCell = stairsF4ToF3 + Vector3Int.up;
            }
            else if (currentFloor == 4)
            {
                currentFloor = 3;

                // EXIT POSITION
                currentCell = stairsF3ToF4 + Vector3Int.down;
            }

            TeleportToCurrentCell();
        }
    }

    private void TeleportToCurrentCell()
    {
        transform.position =
            floorTilemap.GetCellCenterWorld(currentCell);

        targetPosition = transform.position;

        Debug.Log("Current Floor: " + currentFloor);
    }

    private void DetermineCurrentFloor()
    {
        float y = transform.position.y;

        if (y >= 18)
        {
            currentFloor = 4;
        }
        else if (y >= 8)
        {
            currentFloor = 3;
        }
        else if (y >= 0)
        {
            currentFloor = 2;
        }
        else
        {
            currentFloor = 1;
        }
    }

    // fireManager and simulationManager part
    private void CheckDeath()
    {
        if (fireManager.IsCellOnFire(currentCell))
        {
            simulationManager.AgentDied();
        }
    }

    private void CheckExit()
    {
        if (exitTilemap.HasTile(currentCell))
        {
            simulationManager.AgentEscaped();
        }
    }
    // za scenarije
    public void SetSpawnCell(Vector3Int spawnCell)
    {
        currentCell = spawnCell;
        wallCollisionCount = 0;
        blockedFloorCollisionCount = 0;

        transform.position =
            floorTilemap.GetCellCenterWorld(currentCell);

        targetPosition = transform.position;

        isMoving = false;
    }
    // za reset
    public void ResetAgent(Vector3Int spawnCell)
    {
        SetSpawnCell(spawnCell);
    }
    // za genetski algoritam
    public bool TryMove(MoveDirection direction)
    {
        if (isMoving)
            return false;

        Vector3Int moveDirection = Vector3Int.zero;

        switch (direction)
        {
            case MoveDirection.Up:
                moveDirection = Vector3Int.up;
                break;

            case MoveDirection.Down:
                moveDirection = Vector3Int.down;
                break;

            case MoveDirection.Left:
                moveDirection = Vector3Int.left;
                break;

            case MoveDirection.Right:
                moveDirection = Vector3Int.right;
                break;
        }

        Vector3Int nextCell =
            currentCell + moveDirection;

        if (!floorTilemap.HasTile(nextCell))
            return false;

        if (wallTilemap.HasTile(nextCell))
        {
            wallCollisionCount++;
            return false;
        }

        if (
            BlockedFloor1.HasTile(nextCell) ||
            BlockedFloor2.HasTile(nextCell) ||
            BlockedFloor3.HasTile(nextCell) ||
            BlockedFloor4.HasTile(nextCell)
        )
        {
            blockedFloorCollisionCount++;
            return false;
        }

        canUseStairs = true;

        currentCell = nextCell;

        targetPosition =
            floorTilemap.GetCellCenterWorld(currentCell);

        isMoving = true;

        return true;
    }
    public bool IsMoving()
    {
        return isMoving;
    }
    public Vector3Int GetCurrentCell()
    {
        return currentCell;
    }

    public int GetWallCollisionCount()
    {
        return wallCollisionCount;
    }

    public int GetBlockedFloorCollisionCount()
    {
        return blockedFloorCollisionCount;
    }
}
