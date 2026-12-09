using UnityEngine;
using UnityEngine.UI;

// Вешается на Text в сцене. key — английский текст; при смене языка текст меняется сам.
[RequireComponent(typeof(Text))]
public class LocalizedText : MonoBehaviour
{
    public string key;

    void OnEnable()
    {
        Localization.Changed += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        Localization.Changed -= Refresh;
    }

    void Refresh()
    {
        GetComponent<Text>().text = Localization.T(key);
    }
}
