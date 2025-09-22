using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour
{
    private float joystickHorizontal = 0.0f;
    //public Joystick joystick;

    void Update()
    {
        joystickHorizontal = Input.GetAxis("Horizontal");
    }

    public float getHorizontal()
    {
        return joystickHorizontal;
    }
}
