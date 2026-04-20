using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Subtracter : MonoBehaviour
{
    private Item item1 = null;
    private Item item2 = null;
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
            if (item1 == null)
                Debug.Log("Item 1 Null");
            if (item2 == null)
                Debug.Log("Item 2 Null");
            int num1 = item1.GetNum();
            int num2 = item2.GetNum();
            int newNum = num1 - num2;
            belt.PlaceItem(newNum);
            Destroy(item1.gameObject);
            Destroy(item2.gameObject);
            item1 = null;
            item2 = null;
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (building.Placed == true)
        {
            if (belt == null && other.gameObject.CompareTag("Belt"))
            {
                belt = other.gameObject.GetComponent<ConveyerBelt>();
            }
            if (other.gameObject.CompareTag("Item") && belt != null)
            {
                if (item1 == null)
                {
                    item1 = other.gameObject.GetComponent<Item>();
                    if (item1.GetBelt() != belt)
                        item1.GetBelt().RemoveItem();
                    else
                        item1 = null;
                }
                else if (item2 == null)
                {
                    item2 = other.gameObject.GetComponent<Item>();
                    if (item2.GetBelt() != belt)
                        item2.GetBelt().RemoveItem();
                    else
                        item2 = null;
                }
            }
        }
    }
}
