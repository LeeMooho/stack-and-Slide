using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
   public Camera SceneCamera;

    Vector3 prePos;
    Vector3 preCamPos;

    private void Awake() {
        preCamPos = SceneCamera.transform.position;
    }


    void CamMove()
    {
        if (Input.GetMouseButtonDown(0))
        {
            prePos = SceneCamera.ScreenToViewportPoint(Input.mousePosition);
        }

        if (Input.GetMouseButton(0))
            {
            Vector3 direction = prePos - SceneCamera.ScreenToViewportPoint(Input.mousePosition);
            Vector3 Newdirection = new Vector3(direction.y * 100, direction.x * 100, 0);


            SceneCamera.transform.Rotate(new Vector3(1,0,0), Newdirection.x);
            SceneCamera.transform.Rotate(new Vector3(0, 1, 0), Newdirection.y, Space.World);


            prePos = SceneCamera.ScreenToViewportPoint(Input.mousePosition);
        }
    }


    public void SetPos() {
        SceneCamera.transform.rotation = Quaternion.Euler( new Vector3(55, -135, 0));
    }
    
    void Update()
    {
        CamMove();
    }
}
