using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class ColorSwapper : MonoBehaviour
{
    public List<GameObject> targets;
    public List<SpriteRenderer> targetSprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //counts amount of targets in the target list, called for loop
        //a for loop uses a placeholdeer to count through lists or arrays
        //the placeholder int can be used to check each valid position
        for(int i = 0; i < targets.Count; i++)
        {
            Debug.Log("target at index " + i + " is named: " + targets[i].name);
            targetSprites.Add(targets[i].GetComponent<SpriteRenderer>());
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.isPressed)
        {
            //foreach loops enumerate or count through every valid entry in a list
            foreach(SpriteRenderer sr in targetSprites)
            {
                sr.color = Color.red;
            }
        }
    }
}
