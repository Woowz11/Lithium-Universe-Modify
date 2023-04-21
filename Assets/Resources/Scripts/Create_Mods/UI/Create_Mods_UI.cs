using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using System.Text;
using System.IO;
using System.IO.Compression;

public class Create_Mods_UI : MonoBehaviour
{
    public Sprite NullSprite;

    public GameObject NewObject, NewObject_in_object;
    public GameObject NewObjectOpen, SelectedNewObject;

    public GameObject Scene;

    public GameObject DeleteWarning;

    public GameObject NewObject_Position;

    public GameObject Main_Create_Objects;

    public void Start()
    {
        Main_Create_Objects.SetActive(true);
        NewObjectOpen.SetActive(false);
        DeleteWarning.SetActive(false);
        Main_Create_Objects.transform.Find("Mod_Name").GetComponent<TextMeshProUGUI>().text = Main_Menu.NewModificationName;
    }

    public void SaveObject_Data(GameObject go)
    {
        Object_Data od = new Object_Data();
        od = go.GetComponent<Object_Data_GameObject>().OD;

        od.PosX = go.transform.position.x;
        od.PosY = go.transform.position.y;
        od.Rotation = go.transform.eulerAngles.z;
        od.FlipX = go.GetComponent<SpriteRenderer>().flipX;
        od.FlipY = go.GetComponent<SpriteRenderer>().flipY;
        od.Sprite = ConvertSpriteToString(go.GetComponent<SpriteRenderer>().sprite);
    }

    public void CreateObjectFromObject_Data(string str)
    {
        Object_Data od = JsonUtility.FromJson<Object_Data>(str);
        GameObject go = Instantiate(NewObject_in_object, Scene.transform);
        go.name = go.name.Replace("(Clone)", "");
        go.name = go.name + " " + Scene.transform.childCount;
        go.transform.position = new Vector3(od.PosX, od.PosY, go.transform.position.z);
        go.transform.eulerAngles = new Vector3(0, 0, od.Rotation);
        go.GetComponent<SpriteRenderer>().flipX = od.FlipX;
        go.GetComponent<SpriteRenderer>().flipY = od.FlipY;
        Sprite sptr = ConvertStringToSprite(od.Sprite);
        go.GetComponent<SpriteRenderer>().sprite = sptr;
        go.transform.Find("Selection").GetComponent<SpriteRenderer>().sprite = sptr;
        go.transform.Find("Collision").GetComponent<SpriteRenderer>().sprite = sptr;

        go.GetComponent<Object_Data_GameObject>().OD = od;
    }

    public void DeleteObject_in_object()
    {
        if (Camera.main.GetComponent<CameraMovement_Create_Mods>().Selected_Objects_in_Objects.Count != 0)
        {
            List<GameObject> objs = new List<GameObject>();

            for (int i = 0; i < Camera.main.GetComponent<CameraMovement_Create_Mods>().Selected_Objects_in_Objects.Count; i++)
            {
                objs.Add(Camera.main.GetComponent<CameraMovement_Create_Mods>().Selected_Objects_in_Objects[i]);
            }
            for (int i = 0; i < objs.Count; i++)
            {
                Camera.main.GetComponent<CameraMovement_Create_Mods>().Selected_Objects_in_Objects.Remove(objs[i]);
                Destroy(objs[i]);
            }
            Camera.main.GetComponent<CameraMovement_Create_Mods>().LoadAllSettings();
        }
    }

    public void CreateNewObject_in_object()
    {
        CreateObjectFromObject_Data(JsonUtility.ToJson(new Object_Data()));
    }

    public string ConvertSpriteToString(Sprite sprite)
    {
        Sprite_Data SD = new Sprite_Data();

        SD.Size = new Vector2Int(sprite.texture.width, sprite.texture.height);

        Color[] pixels = sprite.texture.GetPixels();
        List<Vector4> colors = new List<Vector4>();

        for (int i = 0; i < pixels.Length; i++)
        {
            colors.Add(new Vector4((int)(pixels[i].r * 255), (int)(pixels[i].g * 255), (int)(pixels[i].b * 255), (int)(pixels[i].a * 255)));
        }
        SD.Colors = colors;

        string result = sprite.name + "|" + SD.Size.x + "|" + SD.Size.y;

        for (int i = 0; i < colors.Count; i++)
        {
            string hex = ColorUtility.ToHtmlStringRGBA(pixels[i]);
            if (hex == "00000000")
            {
                hex = " ";
            }
            result = result + "|" + hex;
        }

        return result;
    }

    public Sprite ConvertStringToSprite(string str)
    {
        if (str != "")
        {
            string[] subs = str.Split("|");

            Sprite_Data SD = new Sprite_Data();

            SD.Size = new Vector2Int(int.Parse(subs[1]), int.Parse(subs[2]));

            for (int i = 3; i < subs.Length; i++)
            {
                Color col;
                if (subs[i] == " ")
                {
                    SD.Colors.Add(new Vector4(0, 0, 0, 0));
                }
                else
                {
                    if (ColorUtility.TryParseHtmlString("#" + subs[i], out col))
                    {
                        SD.Colors.Add(new Vector4(col.r, col.g, col.b, col.a));
                    }
                }
            }




            Texture2D newTexture = new Texture2D(SD.Size.x, SD.Size.y);

            int xy = 0;
            for (int y = 0; y < newTexture.height; y++)
            {
                for (int x = 0; x < newTexture.width; x++)
                {
                    Color color = new Color(SD.Colors[xy].x, SD.Colors[xy].y, SD.Colors[xy].z, SD.Colors[xy].w);
                    newTexture.SetPixel(x, y, color);
                    xy++;
                }
            }
            newTexture.Apply();

            newTexture.filterMode = FilterMode.Point;

            Sprite newSprite = Sprite.Create(newTexture, new Rect(0, 0, newTexture.width, newTexture.height), new Vector2(0.5f, 0.5f), NullSprite.pixelsPerUnit);
            newSprite.name = subs[0];

            return newSprite;
        }
        else
        {
            return NullSprite;
        }
    }

    public enum ButtonSaveData { Create, Save, Clone };
    public GameObject_Saved_Data SaveGameObject_Data_Void_Extra(GameObject obj, ButtonSaveData But)
    {
        GameObject_Saved_Data Save = new GameObject_Saved_Data();
        if (But != ButtonSaveData.Create)
        {
            Save = JsonUtility.FromJson<GameObject_Saved_Data>(obj.GetComponent<NewObject_Data>().GameObject_Data);
        }

        if (But != ButtonSaveData.Clone)
        {
            List<string> SGO = new List<string>();
            for (int i = 0; i < Scene.transform.childCount; i++)
            {
                SaveObject_Data(Scene.transform.GetChild(i).gameObject);
                SGO.Add(JsonUtility.ToJson(Scene.transform.GetChild(i).gameObject.GetComponent<Object_Data_GameObject>().OD));
            }
            Save.Saved_Game_Objects = SGO;

            if (But == ButtonSaveData.Create)
            {
                Save.Name = obj.transform.Find("Background").Find("Name").GetComponent<TextMeshProUGUI>().text;
                Save.NameRus = obj.transform.Find("Background").Find("Name_Rus").GetComponent<TextMeshProUGUI>().text;
            }
            else
            {
                Save.Name = NewObjectOpen.transform.Find("Object_Name").gameObject.GetComponent<TMP_InputField>().text;
                Save.NameRus = NewObjectOpen.transform.Find("Object_Name_ru").gameObject.GetComponent<TMP_InputField>().text;
            }
        }
        else
        {
            Save.Name = obj.transform.Find("Background").Find("Name").GetComponent<TextMeshProUGUI>().text;
            Save.NameRus = obj.transform.Find("Background").Find("Name_Rus").GetComponent<TextMeshProUGUI>().text;
        }
        Save.Date = System.DateTime.Now.TimeOfDay.Hours + ":" + System.DateTime.Now.TimeOfDay.Minutes + " (" + System.DateTime.Now.Date.Day + "." + System.DateTime.Now.Date.Month + "." + System.DateTime.Now.Date.Year + ")";


        return Save;
    }

    public void SaveGameObject_Data_Void(GameObject Obj, ButtonSaveData but)
    {
        GameObject_Saved_Data Save = SaveGameObject_Data_Void_Extra(Obj, but);
        string Saved_Data = JsonUtility.ToJson(Save, true);

        Debug.Log("Data Saved! [Objects = " + Scene.transform.childCount + "] [Size = " + System.Text.ASCIIEncoding.ASCII.GetByteCount(Saved_Data) + " byte] [/n" + Saved_Data + "/n]");

        Obj.GetComponent<NewObject_Data>().GameObject_Data = Saved_Data;
        Obj.transform.Find("Background").Find("Name").GetComponent<TextMeshProUGUI>().text = Save.Name;
        Obj.transform.Find("Background").Find("Name_Rus").GetComponent<TextMeshProUGUI>().text = Save.NameRus;
        Obj.transform.Find("Background").Find("Data").GetComponent<TextMeshProUGUI>().text = Save.Date;
    }

    public void SaveNewObject_in_object()
    {
        SaveGameObject_Data_Void(SelectedNewObject, ButtonSaveData.Save);
        Main_Create_Objects.SetActive(true);
        NewObjectOpen.SetActive(false);

        ClearAllScene();
    }

    public void ClearAllScene()
    {
        GameObject[] list = new GameObject[Scene.transform.childCount];

        for (int i = 0; i < Scene.transform.childCount; i++)
        {
            list[i] = Scene.transform.GetChild(i).gameObject;
        }

        for (int i = 0; i < list.Length; i++)
        {
            Destroy(list[i]);
        }

    }

    public void UndoNewObject_in_object()
    {
        Main_Create_Objects.SetActive(true);
        NewObjectOpen.SetActive(false);
        ClearAllScene();
    }

    public void CreateNewObject_Button()
    {
        GameObject obj = Instantiate(NewObject, NewObject_Position.transform);
        obj.name = "Object" + NewObject_Position.transform.childCount;
        obj.transform.Find("Button").GetComponent<Button>().onClick.AddListener(delegate { SelectNewObject_Button(obj); });

        //float NewObject_Button_Size = 109.6f;
        //NewObject_Position.GetComponent<RectTransform>().sizeDelta = new Vector2(NewObject_Position.GetComponent<RectTransform>().sizeDelta.x, NewObject_Position.GetComponent<RectTransform>().sizeDelta.y + NewObject_Button_Size);
        //NewObject_Position.GetComponent<RectTransform>().anchoredPosition = new Vector2(NewObject_Position.GetComponent<RectTransform>().anchoredPosition.x, NewObject_Position.GetComponent<RectTransform>().anchoredPosition.y - (NewObject_Button_Size / 2));

        SaveGameObject_Data_Void(obj, ButtonSaveData.Create);

    }

    public void CloneObject_Button()
    {
        if (SelectedNewObject != null)
        {
            GameObject obj = Instantiate(SelectedNewObject, NewObject_Position.transform);
            obj.transform.Find("Selected").gameObject.SetActive(false);
            obj.name = "Object" + NewObject_Position.transform.childCount;
            obj.transform.Find("Button").GetComponent<Button>().onClick.AddListener(delegate { SelectNewObject_Button(obj); });
            obj.transform.Find("Background").Find("Name").GetComponent<TextMeshProUGUI>().text = obj.transform.Find("Background").Find("Name").GetComponent<TextMeshProUGUI>().text + " (Clone)";
            obj.transform.Find("Background").Find("Name_Rus").GetComponent<TextMeshProUGUI>().text = obj.transform.Find("Background").Find("Name_Rus").GetComponent<TextMeshProUGUI>().text + " (Clone)";
            obj.GetComponent<NewObject_Data>().GameObject_Data = SelectedNewObject.GetComponent<NewObject_Data>().GameObject_Data;

            SaveGameObject_Data_Void(obj, ButtonSaveData.Clone);
        }
    }

    public void LoadObjectsInObject(GameObject_Saved_Data Save)
    {
        for (int i = 0; i < Save.Saved_Game_Objects.Count; i++)
        {
            CreateObjectFromObject_Data(Save.Saved_Game_Objects[i]);
        }
    }

    public void LoadSaveOnEditor(GameObject_Saved_Data Save)
    {
        NewObjectOpen.transform.Find("Object_Name").GetComponent<TMP_InputField>().text = Save.Name;
        NewObjectOpen.transform.Find("Object_Name_ru").GetComponent<TMP_InputField>().text = Save.NameRus;
    }

    public void Open_Object_Button()
    {
        if (SelectedNewObject != null)
        {
            Main_Create_Objects.SetActive(false);
            NewObjectOpen.SetActive(true);

            if (SelectedNewObject.GetComponent<NewObject_Data>().GameObject_Data != "")
            {
                GameObject_Saved_Data Save = (GameObject_Saved_Data)JsonUtility.FromJson(SelectedNewObject.GetComponent<NewObject_Data>().GameObject_Data, typeof(GameObject_Saved_Data));
                LoadObjectsInObject(Save);
                LoadSaveOnEditor(Save);
            }
        }
    }

    public void Up_Object_Button()
    {
        if (SelectedNewObject != null)
        {
            SelectedNewObject.transform.SetSiblingIndex(SelectedNewObject.transform.GetSiblingIndex() - 1);
        }
    }

    public void Down_Object_Button()
    {
        if (SelectedNewObject != null)
        {
            if (SelectedNewObject.transform.GetSiblingIndex() >= (NewObject_Position.transform.childCount - 1))
            {
                SelectedNewObject.transform.SetSiblingIndex(0);
            }
            else
            {
                SelectedNewObject.transform.SetSiblingIndex(SelectedNewObject.transform.GetSiblingIndex() + 1);
            }
        }
    }

    public void DeleteNewObject_Button()
    {
        if (SelectedNewObject != null)
        {
            DeleteWarning.SetActive(true);
            DeleteWarning.transform.Find("warning").GetComponent<TextMeshProUGUI>().text = "Do you really want to delete the object <color=yellow>[</color>" + SelectedNewObject.transform.Find("Background").Find("Name").GetComponent<TextMeshProUGUI>().text + "<color=yellow>]</color>?";
        }
    }

    public void Delete_Warning_Button_NO()
    {
        DeleteWarning.SetActive(false);
    }

    public void Delete_Warning_Button_YES()
    {
        DeleteWarning.SetActive(false);
        Destroy(SelectedNewObject);
    }

    public void SelectNewObject_Button(GameObject button)
    {
        if (SelectedNewObject != null)
        {
            SelectedNewObject.transform.Find("Selected").gameObject.SetActive(false);
        }

        SelectedNewObject = button;
        SelectedNewObject.transform.Find("Selected").gameObject.SetActive(true);

        NewObjectOpen.transform.Find("Object_Name").GetComponent<TMP_InputField>().text = SelectedNewObject.transform.Find("Background").Find("Name").GetComponent<TextMeshProUGUI>().text;

    }
}
