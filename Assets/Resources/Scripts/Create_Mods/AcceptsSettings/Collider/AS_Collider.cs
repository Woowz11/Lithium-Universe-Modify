using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AS_Collider : MonoBehaviour
{
    public CameraMovement_Create_Mods MCM;
    public GameObject obj;

    public GameObject SelectionCollisionInGroup;
    public GameObject CollisionGroup;
    public GameObject Collision_Katrochka;

    public GameObject IfNullGameObject;

    public void Start()
    {
        MCM = Camera.main.GetComponent<CameraMovement_Create_Mods>();
    }
    public void Load()
    {
        obj = MCM.Selected_Objects_in_Objects[0];
    }

    public void ChangeColliderName()
    {
        if (SelectionCollisionInGroup != null)
        {
            SelectionCollisionInGroup.name = this.gameObject.transform.Find("collider_name").GetComponent<TMP_InputField>().text;
            SelectionCollisionInGroup.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = this.gameObject.transform.Find("collider_name").GetComponent<TMP_InputField>().text;
        }
    }

    public void ChangeTypeCollider()
    {
        collider_Data c = SelectionCollisionInGroup.GetComponent<newcollision_data>().SavedCollision;
        int type = (int)this.gameObject.transform.Find("Collider_type").GetComponent<Slider>().value;

        switch (type)
        {
            case 0:
                c.Type = "Box"; break;
            case 1:
                c.Type = "Sphere"; break;
            case 2: 
                c.Type = "Custom"; break;
        }
    }

    public void CreateCollider()
    {
        GameObject col = Instantiate(Collision_Katrochka, CollisionGroup.transform);
        col.transform.Find("Button").GetComponent<Button>().onClick.AddListener(delegate { SelectedColliderInGround(col); });
        col.name = "New Collision";
        col.transform.Find("number").GetComponent<TextMeshProUGUI>().text = ""+ButtonCount;
        ButtonCount += 1;

        col.GetComponent<newcollision_data>().SavedCollision = new collider_Data();

    }
    public int ButtonCount = 0;
    public void DestroyCollider()
    {
        if (SelectionCollisionInGroup != null)
        {
            Destroy(SelectionCollisionInGroup);
            SelectionCollisionInGroup = null;
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        IfNullGameObject.SetActive(SelectionCollisionInGroup == null ? true : false);
    }

    public void SelectedColliderInGround(GameObject but)
    {
        SelectionCollisionInGroup = but;
        UpdateUI();
    }
}

