using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
   public Camera SceneCamera;

    Vector3 prePos;
    bool dragging;

    void CamMove()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var events = UnityEngine.EventSystems.EventSystem.current;
            dragging = !events || !events.IsPointerOverGameObject(
                Input.touchCount == 0 ? -1 : Input.GetTouch(0).fingerId);
            prePos = SceneCamera.ScreenToViewportPoint(Input.mousePosition);
        }

        if (dragging && Input.GetMouseButton(0))
            {
            Vector3 direction = prePos - SceneCamera.ScreenToViewportPoint(Input.mousePosition);
            Vector3 Newdirection = new Vector3(direction.y * 100, direction.x * 100, 0);


            SceneCamera.transform.Rotate(new Vector3(1,0,0), Newdirection.x);
            SceneCamera.transform.Rotate(new Vector3(0, 1, 0), Newdirection.y, Space.World);


            var events = UnityEngine.EventSystems.EventSystem.current;
            dragging = !events || !events.IsPointerOverGameObject(
                Input.touchCount == 0 ? -1 : Input.GetTouch(0).fingerId);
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
