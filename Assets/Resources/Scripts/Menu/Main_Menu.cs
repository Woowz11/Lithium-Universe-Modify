using System;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Main_Menu : MonoBehaviour
{
    public GameObject Main_Menu_Obj;
    public GameObject Panel_Creates_Mods;

    public GameObject Panel_Create_Mod_Expanded;

    public TextMeshProUGUI GameObject_Version_Numbers, GameObject_Version_Name;

    public static string NewModificationName = "New Modification";

    public void Start()
    {
        UpdateVersionUI();

        CloseAllMenuUI();
    }

    public void CloseAllMenuUI()
    {
        Panel_Creates_Mods.SetActive(false);
        Panel_Create_Mod_Expanded.SetActive(false);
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
    }

    public void PressButton_Create_Mod_Create_Mod_Back()
    {
        Panel_Create_Mod_Expanded.SetActive(false);
        Panel_Creates_Mods.SetActive(true);
    }

    public void CreateMod()
    {
        if (Panel_Create_Mod_Expanded.transform.Find("Mod_Name").GetComponent<TMP_InputField>().text != string.Empty)
        {
            NewModificationName = Panel_Create_Mod_Expanded.transform.Find("Mod_Name").GetComponent<TMP_InputField>().text;
            SceneManager.LoadScene("create_modification");
        }
    }

    public void PressButton_Create_Mod_Create_Mod()
    {
        Panel_Create_Mod_Expanded.SetActive(true);
        Panel_Creates_Mods.SetActive(false);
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
        Debug.Log("Press start");
    }
    public void PressButton_Mods()
    {
        Debug.Log("Press mods");
    }
    public void PressButton_Create_Mod()
    {
        Debug.Log("Press create mod");
        Panel_Creates_Mods.SetActive(true);
    }
    public void PressButton_Settings()
    {
        Debug.Log("Press settings");
    }
    public void PressButton_Quit()
    {
        Debug.Log("Press quit");
        Application.Quit();
    }
}
