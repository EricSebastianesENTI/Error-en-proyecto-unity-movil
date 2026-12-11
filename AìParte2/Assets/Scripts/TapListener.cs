using System;
using UnityEngine;
using UnityEngine.UI;

public class TapListener : MonoBehaviour
{
    private Button button;
    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        button.GetComponentInChildren<TMPro.TMP_Text>().text = "funciona jijija!";
    }
}