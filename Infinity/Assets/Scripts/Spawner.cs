using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Spawner : MonoBehaviour
{

    [SerializeField] private float spawnWait;
    [SerializeField] private GameObject item;
    private float spawnTime;
    private ConveyerBelt belt;
    private Building building;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        building = this.GetComponent<Building>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (building.Placed == true && belt != null && spawnTime <= 0) 
        {
            spawnTime = spawnWait;
            belt.NewItem();
        }
        spawnTime -= 1;

    }

    private void OnTriggerStay2D(Collider2D other) 
    {
        if (building.Placed == true) 
        {
            if (other.gameObject.CompareTag("Belt"))
            {
                belt = other.gameObject.GetComponent<ConveyerBelt>();
            }
        }
        
    }


}
