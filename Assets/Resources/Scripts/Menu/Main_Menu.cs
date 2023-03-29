using System;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

public class Main_Menu : MonoBehaviour
{
    public GameObject Main_Menu_Obj;
    public GameObject Panel_Creates_Mods;

    public TextMeshProUGUI GameObject_Version_Numbers, GameObject_Version_Name;

    public bool Menu_Buttons_Work = true;

    public void Start()
    {
        UpdateVersionUI();

        CloseAllMenuUI();
    }

    public void CloseAllMenuUI()
    {
        Panel_Creates_Mods.SetActive(false);
        Menu_Buttons_Work = true;
    }
    public void UpdateVersionUI()
    {
        GameObject_Version_Numbers.text = Application.version;

        string[] Version_Names = Resources.Load<TextAsset>("Game_Info/Version_Name").text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        string Version_Rus = Version_Names[0].Replace("[RUS] = ", string.Empty);
        string Version_Eng = Version_Names[1].Replace("[EN] = ", string.Empty);

        GameObject_Version_Name.text = Version_Eng;
    }

    public void PressButton_PanelCreateMods_Back()
    {
        Panel_Creates_Mods.SetActive(false);
        Menu_Buttons_Work = true;
    }
    public void PressButton_PanelCreateMods_Create_Mod()
    {

    }
    public void PressButton_PanelCreateMods_Open_Mod()
    {


    }
    public void PressButton_PanelCreateMods_Update_Fix_Mod()
    {

    }

    public void PressButton_Start()
    {
        if (Menu_Buttons_Work)
        {
            Debug.Log("Press start");
        }
    }
    public void PressButton_Mods()
    {
        if (Menu_Buttons_Work)
        {
            Debug.Log("Press mods");
        }
    }
    public void PressButton_Create_Mod()
    {
        if (Menu_Buttons_Work)
        {
            Debug.Log("Press create mod");
            Panel_Creates_Mods.SetActive(true);
            Menu_Buttons_Work = false;
        }
    }
    public void PressButton_Settings()
    {
        if (Menu_Buttons_Work)
        {
            Debug.Log("Press settings");
        }
    }
    public void PressButton_Quit()
    {
        if (Menu_Buttons_Work)
        {
            Debug.Log("Press quit");
            Application.Quit();
        }
    }
}
