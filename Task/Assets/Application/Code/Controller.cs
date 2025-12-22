using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class Controller : MonoBehaviour
{
    public Transform Cube;
    public float Duration;
    public Button Button;

    private void Start()
    {
        Button.onClick.AddListener(Spawn);
    }

    private async void Spawn()
    {
        Instantiate(Cube, this.transform);
        Button.interactable = false;
        await Task.Delay(TimeSpan.FromSeconds(Duration));
        Button.interactable = true;
    }
}
