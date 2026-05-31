using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private bool _isEnabled = false;
    [SerializeField] private int _counter = 0;
    [SerializeField] private float _delay = 0.5f;

    private WaitForSeconds _wait;

    public event Action<int> Changed;

    public void Toggle()
    {
        _isEnabled = _isEnabled == false;
    }

    private void Start()
    {
        _wait = new WaitForSeconds(_delay);
        
        Changed?.Invoke(_counter);
        StartCoroutine(Tick());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator Tick()
    {
        while (true)
        {
            Increase();
            yield return _wait;
        }
    }

    private void Increase()
    {
        if (_isEnabled)
        {
            _counter += 1;
            Changed?.Invoke(_counter);
        }
    }
}
