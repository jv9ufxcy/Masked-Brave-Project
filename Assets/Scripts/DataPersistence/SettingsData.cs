using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SettingsData
{
    private static SettingsData _current;
    public static SettingsData Current
    {
        get
        {
            if (_current == null)
            {
                _current = new SettingsData();
            }
            return _current;
        }
    }
    public OptionsProfile profile;
}
