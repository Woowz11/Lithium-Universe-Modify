using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AS_Transform : MonoBehaviour
{
    public CameraMovement_Create_Mods MCM;
    public GameObject obj;
    public void Start()
    {
        MCM = Camera.main.GetComponent<CameraMovement_Create_Mods>();
    }
    public void Load()
    {
        obj = MCM.Selected_Objects_in_Objects[0];

        this.gameObject.transform.Find("pos_X").GetComponent<TMP_InputField>().text = obj.transform.position.x.ToString();
        this.gameObject.transform.Find("pos_Y").GetComponent<TMP_InputField>().text = obj.transform.position.y.ToString();
        this.gameObject.transform.Find("rot").GetComponent<TMP_InputField>().text = obj.transform.eulerAngles.z.ToString();
    }

    public void SetPosX()
    {
        obj.transform.position = new Vector2(float.Parse(this.gameObject.transform.Find("pos_X").GetComponent<TMP_InputField>().text), obj.transform.position.y);
    }
    public void SetPosY()
    {
        obj.transform.position = new Vector2(obj.transform.position.x, float.Parse(this.gameObject.transform.Find("pos_Y").GetComponent<TMP_InputField>().text));
    }
    public void SetRot()
    {
        obj.transform.eulerAngles = new Vector3(obj.transform.rotation.eulerAngles.x, obj.transform.rotation.eulerAngles.y, float.Parse(this.gameObject.transform.Find("rot").GetComponent<TMP_InputField>().text));
    }
    public void SetPos0()
    {
        obj.transform.position = Vector2.zero;
    }

    public void ToCenter()
    {
        obj.transform.position = new Vector2(Camera.main.gameObject.transform.position.x, Camera.main.gameObject.transform.position.y);
    }

    public void AllZero()
    {
        obj.transform.position = Vector2.zero;
        obj.transform.eulerAngles = new Vector3(obj.transform.rotation.eulerAngles.x, obj.transform.rotation.eulerAngles.y, 0);
    }
}
