using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Building : MonoBehaviour
{


    public bool Placed { get; private set; }
    public BoundsInt area;
    public float SpriteScale;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localScale = new Vector3(SpriteScale, SpriteScale, 1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public float GetSpriteScale() 
    {
        return SpriteScale;
    }

    #region Build Methods

    public bool CanBePlaced() 
    {
        Vector3Int positionInt = GridBuilding.current.gridLayout.LocalToCell(transform.position);
        BoundsInt areaTemp = area;
        areaTemp.position = positionInt;

        if (GridBuilding.current.CanTakeArea(areaTemp)) 
        { 
            return true;
        }

        return false;
    }

    public void Place() 
    {
        Vector3Int positionInt = GridBuilding.current.gridLayout.LocalToCell(transform.position);
        BoundsInt areaTemp = area;
        areaTemp.position = positionInt;
        Placed = true;
        GridBuilding.current.TakeArea(areaTemp);
    }

    #endregion
}
