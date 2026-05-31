using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CounterView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textMesh;
    [SerializeField] private Counter _counter;

    private void OnEnable()
    {
        _counter.Changed += UpdateCounterText;
    }

    private void OnDisable()
    {
        _counter.Changed -= UpdateCounterText;
    }

    private void UpdateCounterText(int value)
    {
        _textMesh.text = value.ToString();
    }
}
