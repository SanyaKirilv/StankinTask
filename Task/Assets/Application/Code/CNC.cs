using System;
using System.Threading.Tasks;
using UnityEngine;

public class CNC : MonoBehaviour
{
    public Animator Animator;
    public static event Action OnStart;
    public static event Action OnDone;

    [Header("Hand Settings")]
    public CollisionObject Input;

    [Header("Other")]
    public float Duration;
    public Transform CNCTransform;

    private void Start()
    {
        Animator.Play("Idle");
        Input.OnEnterCollision += HandleInput;
    }

    private async void HandleInput(Rigidbody @object)
    {
        OnStart?.Invoke();

        @object.transform.parent = CNCTransform;
        @object.transform.localPosition = Vector3.zero;
        @object.transform.localRotation = Quaternion.Euler(Vector3.zero);

        Animator.Play("Start");
        await Task.Delay(TimeSpan.FromSeconds(Duration));
        Animator.Play("Finish");

        OnDone?.Invoke();
    }
}
