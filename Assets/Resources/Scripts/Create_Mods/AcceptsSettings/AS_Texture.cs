using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.IO;
using UnityEditor;

public class AS_Texture : MonoBehaviour
{
    public CameraMovement_Create_Mods MCM;
    public GameObject obj;

    public Sprite sprite;
    public string Sprite_Name;

    public void Start()
    {
        MCM = Camera.main.GetComponent<CameraMovement_Create_Mods>();
    }
    public void Load()
    {
        obj = MCM.Selected_Objects_in_Objects[0];

        sprite = obj.GetComponent<SpriteRenderer>().sprite;
        Sprite_Name = sprite.name;

        this.gameObject.transform.Find("Flip_x").GetComponent<Toggle>().isOn = obj.GetComponent<SpriteRenderer>().flipX;
        this.gameObject.transform.Find("Flip_y").GetComponent<Toggle>().isOn = obj.GetComponent<SpriteRenderer>().flipY;

        ChangeSpriteIcon();
    }

    public void ChangeSpriteIcon()
    {
        this.gameObject.transform.Find("sprite").GetComponent<RawImage>().texture = sprite.texture;
        this.gameObject.transform.Find("text_background").Find("text").GetComponent<TextMeshProUGUI>().text = Sprite_Name;
        this.gameObject.transform.Find("text_background").Find("size").GetComponent<TextMeshProUGUI>().text = "("+sprite.texture.width+" , "+sprite.texture.height+")";
    }

    public void LoadSpriteFromExplorer()
    {
        Texture2D texture = new Texture2D(1, 1);

        string path = EditorUtility.OpenFilePanel("Select new sprite!", "", "png");
        if (path.Length != 0)
        {
            var fileContent = File.ReadAllBytes(path);
            texture.LoadImage(fileContent);
        }

        texture.filterMode = FilterMode.Point;
        Sprite newSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), Camera.main.transform.Find("Canvas").GetComponent<Create_Mods_UI>().NullSprite.pixelsPerUnit);
        Sprite_Name = (path.Split("/")[path.Split("/").Length - 1]).Replace(".png", "");
        newSprite.name = Sprite_Name;
        sprite = newSprite;
        ChangeSpriteIcon();
        obj.GetComponent<SpriteRenderer>().sprite = sprite;
        obj.transform.Find("Selection").GetComponent<SpriteRenderer>().sprite = sprite;
        obj.transform.Find("Collision").GetComponent<SpriteRenderer>().sprite = sprite;
        Destroy(obj.GetComponent<PolygonCollider2D>());
        obj.AddComponent<PolygonCollider2D>();
    }

    public void Slider_Background_Color()
    {
        this.gameObject.transform.Find("sprite_background").GetComponent<RawImage>().color = new Color(1-this.gameObject.transform.Find("Background_color").GetComponent<Slider>().value,1-this.gameObject.transform.Find("Background_color").GetComponent<Slider>().value,1-this.gameObject.transform.Find("Background_color").GetComponent<Slider>().value,1);
    }

    public void Flip_X()
    {
        obj.GetComponent<SpriteRenderer>().flipX = this.gameObject.transform.Find("Flip_x").GetComponent<Toggle>().isOn;
        obj.transform.Find("Selection").GetComponent<SpriteRenderer>().flipX = this.gameObject.transform.Find("Flip_x").GetComponent<Toggle>().isOn;
    }
    public void Flip_Y()
    {
        obj.GetComponent<SpriteRenderer>().flipY = this.gameObject.transform.Find("Flip_y").GetComponent<Toggle>().isOn;
        obj.transform.Find("Selection").GetComponent<SpriteRenderer>().flipY = this.gameObject.transform.Find("Flip_y").GetComponent<Toggle>().isOn;
    }

}
