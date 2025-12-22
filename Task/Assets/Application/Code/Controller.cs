using System;
using Cysharp.Threading.Tasks;
using UnityExtensions;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Controller : MonoBehaviour
{
    public string API;
    public string LocalJSON;
    public Value Value;

    public Transform Cube;
    public Transform Cylinder;

    private void Start()
    {
        GetValue().Forget();
    }

    private async UniTask GetValue()
    {
        Response response = await NetworkUtility.Request.Get.Data(API, timeout: 4);
        DebugLog.Assert(response.Success, response.JSON, response.JSON);

        if (!response.Success)
        {
            response.JSON = LocalJSON;
        }

        Value = response.Convert<Value>();
        
        for (int i = 0; i < Value.elements.Count; i++)
        {
            Element element = Value.elements[i];
            Spawn(element);
            await UniTask.Delay(TimeSpan.FromSeconds(element.delay));
        }
    }

    private void Spawn(Element element)
    {
        Transform prefab = GetTransform(element.name);
        GameObject go = Instantiate(prefab.gameObject, this.transform.position, Quaternion.identity, this.transform);
        go.transform.localScale = element.size * 0.25f;
        
        MeshRenderer renderer = go.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.material.color = element.color;
        }
    }

    private Transform GetTransform(string name)
    {
        switch (name)
        {
            case "Cube":
                return Cube;
            case "Cylinder":
                return Cylinder;
            default:
                return Cube;
        }
    }
}
