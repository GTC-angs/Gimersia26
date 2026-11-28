using System;
using UnityEngine.InputSystem;
using UnityEngine;

public class HUDManager : MonoBehaviour
{

    [SerializeField]private GameObject switchToolHUD;

    enum SwitchTool
    {
        Tool_A = 0,
        Tool_B = 1,
        Tool_C = 2,
        Tool_D = 3,   
    }

    enum Mood
    {
        Happy, // :D
        Okay, // :)
        Moderate, // still :)
        Distrubed, // :(
        Iritatted // :{|
    }

    SwitchTool switchTool = 0;

    void Start()
    {
    }

    void Update()
    {
        if(Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
               switchTool  -= 1; 
            }
            else if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                switchTool += 1;
            }
        }
    }
}
