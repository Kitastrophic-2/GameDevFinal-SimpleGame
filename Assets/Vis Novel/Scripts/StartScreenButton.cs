using UnityEngine;

public class StartScreenButton : MonoBehaviour
{
    public GameObject StartButton;

    private void Update()
    {
        if (StartButton.wasPressedThisFrame) ;
    }
}
