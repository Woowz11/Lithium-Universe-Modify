using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraMovement_Create_Mods : MonoBehaviour
{
    public List<GameObject> Selected_Objects_in_Objects = new List<GameObject>();

    public GameObject MouseOnThisObject;
    public GameObject LastClickedObject;

    public bool Drag;
    public Vector3 OffSet_Drag;

    public KeyCode MoreSelection = KeyCode.LeftControl;

    public GameObject Settings;

    public void Start()
    {
        Settings.SetActive(false);
    }

    public void LoadAllSettings()
    {

        if (Selected_Objects_in_Objects.Count == 1)
        {
            Settings.SetActive(true);
            for (int i = 0; i < Settings.transform.GetChild(0).childCount; i++)
            {
                Settings.transform.GetChild(0).GetChild(i).gameObject.SendMessage("Load");
            }
        }
        else
        {
            Settings.SetActive(false);
        }
    }

    public void ClickedObject(GameObject obj)
    {
        if (!Input.GetKey(MoreSelection))
        {
            ClearAllSelection();
        }
        Selected_Objects_in_Objects.Add(obj);
        obj.transform.Find("Selection").gameObject.SetActive(true);

        LastClickedObject = obj;
    }

    public void ClearAllSelection()
    {
        List<GameObject> S = new List<GameObject>();
        for (int i = 0; i < Selected_Objects_in_Objects.Count; i++)
        {
            S.Add(Selected_Objects_in_Objects[i]);
        }

        for (int i = 0; i < S.Count; i++)
        {
            UnClickedObject(S[i]);
        }
    }

    public void UnClickedObject(GameObject obj)
    {
        Selected_Objects_in_Objects.Remove(obj);
        obj.transform.Find("Selection").gameObject.SetActive(false);
    }

    public void MouseEvent()
    {
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

        if (hit.collider != null)
        {
            if (hit.collider.gameObject.tag == "New_Physic_Object")
            {
                MouseOnThisObject = hit.collider.gameObject;
            }
            else
            {
                MouseOnThisObject = hit.collider.gameObject.transform.parent.gameObject;
            }
        }
        else
        {
            MouseOnThisObject = null;
        }
    }

    public void OnMouseDown_(bool HaveObject)
    {
        if (HaveObject)
        {
            OffSet_Drag = MouseOnThisObject.transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
            ClickedObject(MouseOnThisObject);
            Drag = true;
        }
        else
        {
            ClearAllSelection();
            Drag = false;
        }
        LoadAllSettings();
    }

    public void OnMouseUp_()
    {
        Drag = false;
        LoadAllSettings();
    }

    public void Update()
    {
        MouseEvent();

        if (Input.GetMouseButtonDown(0))
        {
            if (MouseOnThisObject != null)
            {

                OnMouseDown_(true);

            }
            else
            {
                if (!Input.GetKey(MoreSelection))
                {
                    if (!MouseOverUI())
                    {
                        OnMouseDown_(false);
                    }
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            OnMouseUp_();
        }

        if (Drag)
        {
            Vector2 mp = Camera.main.ScreenToWorldPoint(Input.mousePosition) + OffSet_Drag;
            if (LastClickedObject != null)
            {
                LastClickedObject.transform.position = new Vector3(mp.x, mp.y, 0);
            }
        }
    }

    public bool MouseOverUI()
    {
        return EventSystem.current.IsPointerOverGameObject();
    }
}
