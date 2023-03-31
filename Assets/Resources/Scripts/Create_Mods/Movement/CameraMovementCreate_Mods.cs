using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement_Create_Mods : MonoBehaviour
{
    public List<GameObject> Selected_Objects_in_Objects = new List<GameObject>();

    public bool Drag;
    public Vector3 OffSet_Drag;
    
    public void ClickedObject(GameObject obj)
    {
        Selected_Objects_in_Objects.Clear();
        Selected_Objects_in_Objects.Add(obj);
    }

    public void FixedUpdate()
    {
        if (Drag)
        {
            for (int i = 0; i < Selected_Objects_in_Objects.Count; i++)
            {
                Vector2 mp = Camera.main.ScreenToWorldPoint(Input.mousePosition) + OffSet_Drag;
                Selected_Objects_in_Objects[i].transform.position = new Vector3(mp.x, mp.y, 0);
            }
        }
    }
}
