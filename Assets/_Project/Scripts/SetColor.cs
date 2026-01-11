using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetColor : MonoBehaviour
{
    ColorManager _colorManager;
    MeshRenderer _mr;

    private void Awake()
    {
        _mr = GetComponent<MeshRenderer>();
        _colorManager = FindAnyObjectByType<ColorManager>();
    }
    private void OnMouseDown()
    {
        _mr.material.color = _colorManager.color;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            _mr.material.SetColor("_BaseColor", Color.white);
        }
    }
}
