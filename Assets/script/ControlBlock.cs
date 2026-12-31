using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlBlock : MonoBehaviour
{

    public bool LeftArrow;
    public bool UpArrow;
    public bool RightArrow;
    public bool DownArrow;
    public bool UpMove;
    public bool DownMove;
    public bool XRotation;
    public bool YRotation;
    public bool ZRotation;

    public void MoveLeft() {
        LeftArrow = true;
    }

    public void MoveUpArrow() {
        UpArrow = true;
    }
    public void MoveRight() {
        RightArrow = true;
    }
    public void MoveDownArrow() {
        DownArrow = true;
    }
    public void MoveUp() {
        UpMove = true;
    }
    public void MoveDown() {
        DownMove = true;
    }
    public void RotateX() {
        XRotation = true;
    }
    public void RotateY() {
        YRotation = true;
    }
    public void RotateZ() {
        ZRotation = true;
    }






}
