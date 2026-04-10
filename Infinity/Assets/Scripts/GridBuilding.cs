using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;

public class GridBuilding : MonoBehaviour
{
    public static GridBuilding current;

    public GridLayout gridLayout;
    public Tilemap MainTilemap;
    public Tilemap TempTilemap;

    private static Dictionary<TileType, TileBase> tileBases = new Dictionary<TileType, TileBase>();
    private BoundsInt[] buildings = new BoundsInt[1000];
    private int buildingCount;

    private Building temp;
    private Vector3 prevPos;
    private BoundsInt prevArea;
    private bool selected = false;

    #region Unity Methods

    void Awake()
    {
        current = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string tilePath = @"Prefab/";
        tileBases.Add(TileType.Empty, null);
        tileBases.Add(TileType.White, Resources.Load<TileBase>(tilePath + "Base"));
        tileBases.Add(TileType.Green, Resources.Load<TileBase>(tilePath + "Green"));
        tileBases.Add(TileType.Red, Resources.Load<TileBase>(tilePath + "Red"));
    }

    // Update is called once per frame
    void Update()
    {
        if (!temp) 
        {
            return;
        }

        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        if (!temp.Placed)
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int cellPos = gridLayout.LocalToCell(touchPos);

            if (prevPos != cellPos)
            {
                temp.transform.localPosition = gridLayout.CellToLocalInterpolated(cellPos + new Vector3(0.98f, 0.98f , 0));
                prevPos = cellPos;
                FollowBuilding();
            }
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            if (temp.CanBePlaced())
            {
                temp.Place();
            }
        }
        else if (Input.GetKeyDown(KeyCode.Escape)) 
        {
            ClearArea();
            Destroy(temp.gameObject);
        }
    }

    #endregion

    public void InitalizeWithBuilding(GameObject building) 
    {
        if (!selected)
        {
            temp = Instantiate(building, Vector3.zero, Quaternion.identity).GetComponent<Building>();
            FollowBuilding();
            selected = true;
        }
        else 
        { 
            temp = null;
            selected = false;
        }
        
    }

    private void ClearArea() 
    {
        TileBase[] toClear = new TileBase[prevArea.size.x * prevArea.size.y];
        FillTiles(toClear, TileType.White);
        TempTilemap.SetTilesBlock(prevArea, toClear);
    }

    public bool CanTakeArea(BoundsInt area) 
    {
        TileBase[] baseArray = GetTilesBlock(area, TempTilemap);
        foreach (var b in baseArray) 
        {
            if (b != tileBases[TileType.Green]) 
            {
                Debug.Log("Cannot Place Here");
                return false;
            }
        }
        return true;
    }

    public void TakeArea(BoundsInt area) 
    { 
        SetTilesBlock(area, TileType.Empty, TempTilemap);
        SetTilesBlock(area, TileType.Empty, MainTilemap);
        buildings[buildingCount + 1] = area;
        buildingCount++;
        temp = null;
        selected = false;
    }

    private void FollowBuilding() 
    {
        ClearArea();

        temp.area.position = gridLayout.WorldToCell(temp.gameObject.transform.position);
        BoundsInt buildingArea = temp.area;
  
        TileBase[] baseArray = GetTilesBlock(prevArea, TempTilemap);

        int size = baseArray.Length;
        TileBase[] tileArray = new TileBase[size];

        if (selected == false)
        {
            for (int i = 0; i < baseArray.Length; i++)
            {
                if (baseArray[i] == tileBases[TileType.White] || tileBases[TileType.Green])
                {
                    tileArray[i] = tileBases[TileType.White];
                }
                else
                {
                    FillTiles(tileArray, TileType.Empty);
                    break;
                }
            }
        }

        baseArray = GetTilesBlock(buildingArea, TempTilemap);

        size = baseArray.Length;
        tileArray = new TileBase[size];

        for (int i = 0; i < baseArray.Length; i++) 
        {
            if (baseArray[i] == tileBases[TileType.White] || tileBases[TileType.Green])
            {
                tileArray[i] = tileBases[TileType.Green];
                FillTiles(tileArray, TileType.Green);
            }
            else 
            {
                FillTiles(tileArray, TileType.Red);
                break;
            }
        }

        TempTilemap.SetTilesBlock(buildingArea, tileArray);
        prevArea = buildingArea;
    } 


    private static TileBase[] GetTilesBlock(BoundsInt area, Tilemap tilemap)
    {
        TileBase[] array = new TileBase[area.size.x * area.size.y];
        int counter = 0;

        foreach (var v in area.allPositionsWithin) 
        {
            Vector3Int pos = new Vector3Int(v.x, v.y, 0);
            array[counter] = tilemap.GetTile(pos);
            counter++;
        }
        return array;
    }

    private static void SetTilesBlock(BoundsInt area, TileType type, Tilemap tilemap) 
    {
        int size = area.size.x * area.size.y * area.size.z;
        TileBase[] tileArray = new TileBase[size];
        FillTiles(tileArray, type);
        tilemap.SetTilesBlock(area, tileArray);
    }

    private static void FillTiles(TileBase[] arr, TileType type) 
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == tileBases[TileType.Empty] || tileBases[TileType.Red])
            {
                arr[i] = tileBases[TileType.Empty];
            }
            arr[i] = tileBases[type];
        }
    
    }

}

public enum TileType 
{ 
    Empty,
    White,
    Green,
    Red
}
