using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityExtensions;
using UnityEngine;

[Serializable]
public class Value
{
    public List<Element> elements;
}

[Serializable]
public class Element
{
    public string name;
    public float delay;
    public Color color;
    public Vector3 size;
}
