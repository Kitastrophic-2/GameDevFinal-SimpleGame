
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DialogueScript : MonoBehaviour
{
    public TextMeshPro Text;
    public SpriteRenderer Character;

    public List<DialogueLine> Lines;
    public int Index = 0;

    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ImprintLine();
    }

    // Update is called once per frame
    void Update()
    {
        //figure out how to replace mouse click with button
        if(Input.GetButton("NextButton"))
        {
            Index++;
            ImprintLine();
        }
    }

    public void ImprintLine()
    {
        DialogueLine current = Lines[Index];
        Text.text = current.Text;
    }

    public void NextLine()
    {
        Index++;
        ImprintLine();
    }

    public void ChangeText(string t)
    {
        Text.text = t;
    }

    [System.Serializable]
    public class dialogueLine
    {
        public string Text;
        public string Character;
        public string Background;
    }
}
