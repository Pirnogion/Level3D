using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scale : MonoBehaviour
{
    [SerializeField] private Vector3 _destination;
    [SerializeField] private float _speed;

    private Vector3 _initial;

    private void Start()
    {
        _initial = transform.localScale;
    }

    private void Update()
    {
        if (transform.localScale != _destination)
        {
            transform.localScale = Vector3.MoveTowards(transform.localScale, _destination, _speed * Time.deltaTime);
        }
        else
        {
            var temp = _initial;

            _initial = _destination;
            _destination = temp;
        }
    }
}
