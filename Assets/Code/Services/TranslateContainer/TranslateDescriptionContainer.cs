using System;
using System.Linq;
using UnityEngine;

[Serializable]
public class TranslateDescriptionContainer
{
    [SerializeField] private TranslateDescription[] _description;

    public string GetDescription(string langCode)
    {
        string result = _description.FirstOrDefault(l => langCode == l.LangCode).Description;

        if (string.IsNullOrEmpty(result))
            throw new ArgumentNullException(nameof(langCode));

        return result;
    }
}