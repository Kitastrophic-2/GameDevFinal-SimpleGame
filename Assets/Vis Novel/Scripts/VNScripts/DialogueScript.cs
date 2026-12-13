
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DialogueScript : MonoBehaviour
{
    public TextMeshPro Text;
    public SpriteRenderer Character;

    public Sprite Pest;
    public Sprite You;

    public List<DialogueLine> Lines;
    public int Index = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ImprintLine();
    }

    // Update is called once per frame
    private void Update()
    {

    }

    public void ImprintLine()
    {
        if (Index >= Lines.Count)
        {
            SceneManager.LoadScene("End Game");
            return;
        }
        DialogueLine current = Lines[Index];
        Text.text = current.Text;
        Character.sprite = GetCharacter(current.Character);

        
    }

    public Sprite GetCharacter(string who)
    {
        if (who == "Pest") return Pest;
        if (who == "You") return You;
        return Character.sprite;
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
    }
}
