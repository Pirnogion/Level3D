using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slide : MonoBehaviour
{
    [SerializeField] private Vector3 _destination;
    [SerializeField] private float _speed;

    private Vector3 _initial;
    
    private void Start()
    {
        _initial = transform.position;
    }

    private void Update()
    {
        if (transform.position != _destination)
        {
            transform.position = Vector3.MoveTowards(transform.position, _destination, _speed * Time.deltaTime);
        }
        else
        {
            var temp = _initial;

            _initial = _destination;
            _destination = temp;
        }
    }
}
