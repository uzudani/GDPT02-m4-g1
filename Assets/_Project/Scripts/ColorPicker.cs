using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorPicker : MonoBehaviour
{
    [SerializeField] ColorManager _colorManager;
    MeshRenderer _mr;

    private void Awake()
    {
        _mr = GetComponent<MeshRenderer>();
    }

    private void OnMouseDown()
    {
        _colorManager.color = _mr.material.color;
        _colorManager.SetColorManager(_mr.material.color);
    }
}
