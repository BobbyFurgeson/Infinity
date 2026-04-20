using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Item : MonoBehaviour
{

    private int num;
    private TMP_Text textDisplay;
    private ConveyerBelt belt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textDisplay = GetComponentInParent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        textDisplay.text = num.ToString();
    }

    public int GetNum() 
    { 
        return num;
    }

    public void SetNum(int temp) 
    {
        num = temp;
    }

    public ConveyerBelt GetBelt() 
    { 
        return belt;
    }

    public void SetBelt(ConveyerBelt temp) 
    {
        belt = temp;
    }
}
