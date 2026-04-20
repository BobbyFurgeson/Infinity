using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class ConveyerBelt : MonoBehaviour
{

    [System.Serializable]
    public class ConveyerBeltItem 
    {
        public Transform item;
        [HideInInspector]public float currentLerp;
        [HideInInspector] public int startPoint;

    }

    [SerializeField] private GameObject newItem;
    [SerializeField] private float itemSpacing;
    [SerializeField] private float speed;
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private List<ConveyerBeltItem> _items;

    private int currentNum = 0;


    private void FixedUpdate()
    {
        for (int i = currentNum; i < _items.Count; i++)
        {
            ConveyerBeltItem beltItem = _items[i];
            Transform item = _items[i].item;

            if (i > 0)
            {
                if (Vector3.Distance(item.position, _items[i - 1].item.position) <= itemSpacing)
                {
                    continue;
                }
            }

            item.transform.position = Vector3.Lerp(_lineRenderer.GetPosition(beltItem.startPoint), _lineRenderer.GetPosition(beltItem.startPoint + 1), beltItem.currentLerp);
            float distance = Vector3.Distance(_lineRenderer.GetPosition(beltItem.startPoint), _lineRenderer.GetPosition(beltItem.startPoint + 1));
            beltItem.currentLerp += (speed * Time.deltaTime) / distance;

            if (beltItem.currentLerp >= 1)
            {
                if (beltItem.startPoint + 2 < _lineRenderer.positionCount)
                {
                    beltItem.currentLerp = 0;
                    beltItem.startPoint++;
                }
                else
                {
                    //end of belt
                }

            }
        }
    }


    public void NewItem() 
    {
        GameObject temp = Instantiate(newItem, Vector3.zero, Quaternion.identity);
        temp.GetComponent<Item>().SetBelt(this);
        temp.GetComponent<Item>().SetNum(1);
        ConveyerBeltItem spawnedItem = new ConveyerBeltItem();
        spawnedItem.item = temp.transform;
        _items.Add(spawnedItem);
    }

    public void PlaceItem(int num)
    {
        GameObject temp = Instantiate(newItem, Vector3.zero, Quaternion.identity);
        temp.GetComponent<Item>().SetBelt(this);
        temp.GetComponent<Item>().SetNum(num);
        ConveyerBeltItem spawnedItem = new ConveyerBeltItem();
        spawnedItem.item = temp.transform;
        _items.Add(spawnedItem);
    }

    public void RemoveItem()
    {
        _items.RemoveAt(currentNum);
    }

}
