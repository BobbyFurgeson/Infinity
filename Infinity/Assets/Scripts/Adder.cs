using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Adder : MonoBehaviour
{

    private GameObject item1;
    private GameObject item2;
    private Building building;
    private ConveyerBelt belt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        building = this.GetComponent<Building>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (item1 != null && item2 != null) 
        {
            Item numChange1 = item1.GetComponent<Item>();
            int num1 = numChange1.GetNum();
            Item numChange2 = item2.GetComponent<Item>();
            int num2 = numChange2.GetNum();
            int newNum = num1 + num2;
            numChange1.SetNum(newNum);
            belt.PlaceItem(item1);
        }
    }


    private void OnTriggerStay2D(Collider2D other)
    {
        if (building.Placed == true)
        {
            if (other.gameObject.CompareTag("Item"))
            {
                if (item1 != null) 
                {
                    item1 = other;
                }
                if (item2 != null)
                {
                    item2 = other;
                }
            }
            if (other.gameObject.CompareTag("Belt"))
            {
                belt = other.gameObject.GetComponent<ConveyerBelt>();
            }
        }

    }

}
