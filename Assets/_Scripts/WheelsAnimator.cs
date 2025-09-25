using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelsAnimator : MonoBehaviour
{
    public Animator frontLeftWheel;
    public Animator frontRightWheel;
    public Animator rearLeftWheel;
    public Animator rearRightWheel;

    public CarController carController;

    // Update is called once per frame
    private void Update()
    {
        if (CarController.isMove == false || carController.speed <= 0)
        {
            this.DisableAnimator();
        }
        else
        {
            this.EnableAnimator();
        }

        if (Input.GetKeyDown("d"))
        {          
            this.TurnRight();
        }

        if (Input.GetKeyUp("d"))
        {
            this.DisableTurnRight();
        }

        if (Input.GetKeyDown("a"))
        {         
            this.TurnLeft();
        }

        if (Input.GetKeyUp("a"))
        {
            this.DisableTurnLeft();
        }
    }

    void TurnRight()
    {
        frontLeftWheel.SetBool("isTurnRight", true);
        frontRightWheel.SetBool("isTurnRight", true);
    }

    void TurnLeft()
    {
        frontLeftWheel.SetBool("isTurnLeft", true);
        frontRightWheel.SetBool("isTurnLeft", true);
    }

    void DisableTurnLeft()
    {
        frontLeftWheel.SetBool("isTurnLeft", false);
        frontRightWheel.SetBool("isTurnLeft", false);
    }

    void DisableTurnRight()
    {
        frontLeftWheel.SetBool("isTurnRight", false);
        frontRightWheel.SetBool("isTurnRight", false);
    }

    void DisableAnimator()
    {
        frontLeftWheel.speed = 0f;
        frontRightWheel.speed = 0f;
        rearLeftWheel.speed = 0f;
        rearRightWheel.speed = 0f;
    }

    void EnableAnimator()
    {
        frontLeftWheel.speed = 1f;
        frontRightWheel.speed = 1f;
        rearLeftWheel.speed = 1f;
        rearRightWheel.speed = 1f;
    }
}
