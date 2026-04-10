using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConveyerMaker : MonoBehaviour
{
    public GameObject linePrefab; // conveyer prefab
    public float minDistance = 0.1f; // Minimum distance to add a new point

    private LineRenderer activeLine;
    private Vector3 lastPosition;
    private bool next;
    private bool ready;

    void Awake() 
    {
        ready = false;
    }


    void Update()
    {
        if (ready == true)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) // leave
            {
                activeLine.positionCount--;
                activeLine = null;
                ready = false;
            }
            if (Input.GetMouseButtonDown(0) && activeLine == null) // Initial click
            {
                SpawnLine();
            }
            if (activeLine != null)
                UpdateLine();
            if (Input.GetMouseButton(0) && activeLine != null) // secondary click
            {
                UpdateNextLine();
            }
        }
    }

    void SpawnLine()
    {
        GameObject newLine = Instantiate(linePrefab, GetWorldMousePosition(), Quaternion.identity);
        activeLine = newLine.GetComponent<LineRenderer>();

        // Reset point count and set the first point
        activeLine.positionCount = 1;
        Vector3 mousePos = GetWorldMousePosition();
        activeLine.SetPosition(0, mousePos);
        lastPosition = mousePos;
        next = false;
    }

    void UpdateLine()
    {
        if(next == false) 
        {
            activeLine.positionCount++;
            next = true;
        }
        Vector3 currentPos = GetWorldMousePosition();
        if (Vector3.Distance(currentPos, lastPosition) > minDistance)
        {
            activeLine.SetPosition(activeLine.positionCount - 1, currentPos);
        }
    }

    void UpdateNextLine()
    {
        Vector3 currentPos = GetWorldMousePosition();
        if (Vector3.Distance(currentPos, lastPosition) > minDistance)
        {
            activeLine.SetPosition(activeLine.positionCount - 1, currentPos);
            lastPosition = currentPos;
            next = false;
        }
    }

    Vector3 GetWorldMousePosition()
    {
        float snapInterval = .05f;
        Vector3 mousePos = Input.mousePosition;
        Vector3 roundMousePos = Camera.main.ScreenToWorldPoint(mousePos);
        roundMousePos = new Vector3(Mathf.RoundToInt(roundMousePos.x), Mathf.RoundToInt(roundMousePos.y), mousePos.z = Camera.main.nearClipPlane);
        return roundMousePos;
    }

    public void Active() 
    { 
        ready = true;
    }
}
