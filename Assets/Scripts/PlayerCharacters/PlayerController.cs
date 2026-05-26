using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public static class PlayerController
{
    public enum Input { UP, DOWN, LEFT, RIGHT, SPRINT_HELD, ATTACK_HELD};

    private static float _buttonPressMargin = 0.2f;
    public static List<Input> GetInputs()
    {
        List<Input> inputs = new List<Input>();

        var gamepad = Gamepad.current;
        if (gamepad == null) return inputs; // No controller connected


        float rTrigger = gamepad.rightTrigger.ReadValue();
        float lTrigger = gamepad.leftTrigger.ReadValue();

        // Adds SPRINT_HELD or ATTACK_HELD with respective priority when pressed
        if (rTrigger > _buttonPressMargin)
        {
            inputs.Add(Input.SPRINT_HELD);
        }
        else if (lTrigger > _buttonPressMargin)
        {
            inputs.Add(Input.ATTACK_HELD);
        }

        Vector2 move = gamepad.leftStick.ReadValue();

        // Adds RIGHT, LEFT, UP, or DOWN with respective priority when pressed
        if (Mathf.Abs(move.x) > _buttonPressMargin)
        {
            if (move.x > 0)
            {
                inputs.Add(Input.RIGHT);
            }
            else
            {
                inputs.Add(Input.LEFT);
            }
        }
        else
        {
            if (Mathf.Abs(move.y) > _buttonPressMargin)
            {
                if (move.y > 0)
                {
                    inputs.Add(Input.UP);
                }
                else
                {
                    inputs.Add(Input.DOWN);
                }
            }
        }

        return inputs;
    }
}
