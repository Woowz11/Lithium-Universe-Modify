using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Object_Data_GameObject : MonoBehaviour
{
    public Object_Data OD;

    private bool drag;
    public void OnMouseDown()
    {
        Camera.main.GetComponent<CameraMovement_Create_Mods>().OffSet_Drag = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Camera.main.GetComponent<CameraMovement_Create_Mods>().ClickedObject(this.gameObject);
        Camera.main.GetComponent<CameraMovement_Create_Mods>().Drag = true;
    }

    public void OnMouseUp()
    {
        Camera.main.GetComponent<CameraMovement_Create_Mods>().Drag = false;
    }
}
