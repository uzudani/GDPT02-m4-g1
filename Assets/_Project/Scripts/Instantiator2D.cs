using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Instantiator2D : MonoBehaviour
{
    [SerializeField] GameObject pannelloPrefab;

    [Header("Righe")]
    [SerializeField] private int _rowLine = 6;
    [SerializeField] private int _colLine = 6;

    [Header("Offsets")]
    [SerializeField] private float _spaceRow = 1.2f;
    [SerializeField] private float _spaceCol = 1.2f;

    private void Start()
    {
        for (int i = 0; i < _rowLine; i++)
        {
            for (int j = 0; j < _colLine; j++)
            {
                GameObject pannello = Instantiate(pannelloPrefab);
                pannello.transform.position = new Vector3(transform.position.x + _spaceRow * i, transform.position.y, transform.position.z - _spaceCol * j);
            }
        }
    }
}
