using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.IO;
public class Auto_Game_Version : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;


    private const string initialVersion = "0.0.0";
    public void OnPreprocessBuild(BuildReport report)
    {
        UpdateVersion(GetVersion());
    }

    private string GetVersion()
    {
        return PlayerSettings.bundleVersion;
    }

    private void SaveVersionToHistory(string version, string version_name, string version_name_eng)
    {
        string version_history = Resources.Load<TextAsset>("Game_Info/Editor_Save/Version_History").text;
        version_history = version_history + "[" + version + "][" + DateTime.Now.ToString() + "](" + version_name + ")(" + version_name_eng + ")" + Environment.NewLine;
        TextAsset TA = Resources.Load<TextAsset>("Game_Info/Editor_Save/Version_History");
        File.WriteAllText(AssetDatabase.GetAssetPath(TA),version_history);
        EditorUtility.SetDirty(TA);
    }

    private void UpdateVersion(string version)
    {
        string[] Version_Names = Resources.Load<TextAsset>("Game_Info/Version_Name").text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        string Version_Rus = Version_Names[0].Replace("[RUS] = ", string.Empty);
        string Version_Eng = Version_Names[1].Replace("[EN] = ", string.Empty);

        string[] version_parts = version.Split(".");

        string version_new = version_parts[0] + version_parts[1] + version_parts[2];

        int version_int = int.Parse(version_new);
        version_int++;
        version_new = "00" + version_int.ToString();

        string First_i, Middle_i, Last_i;
        First_i = version_new.Substring(0, version_new.Length - 2);
        Middle_i = version_new.Substring(version_new.Length - 2, 1);
        Last_i = version_new.Substring(version_new.Length - 1, 1);

        if (First_i.Length > 2 && First_i.ToCharArray()[0].ToString() == "00")
        {
            First_i.Remove(0, 2);
        }

        if (First_i.Length > 1 && First_i.ToCharArray()[0].ToString() == "0")
        {
            First_i.Remove(0, 1);
        }

        string result = First_i + "." + Middle_i + "." + Last_i;

        SaveVersionToHistory(result, Version_Rus, Version_Eng);
        PlayerSettings.bundleVersion = result;
    }
}
