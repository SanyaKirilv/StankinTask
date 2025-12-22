using System.Collections.Generic;
using UnityEngine;

public class Hand : MonoBehaviour
{
    public Animator Animator;

    [Header("Hand Settings")]
    public CollisionObject Input;
    public CollisionObject Output;
    public CollisionObject Grab;

    [Header("Other")]
    public Transform GrabTransform;

    private bool _pendingProcess;

    private void Start()
    {
        Animator.Play("Idle");

        Input.OnEnterCollision += HandleInput;
        Output.OnEnterCollision += HandleOutput;

        CNC.OnStart += HandleCNCStart;
        CNC.OnDone += HandleCNCEnd;
    }

    private void HandleInput(Rigidbody @object)
    {
        _pendingProcess = false;
        Animator.Play("Input");
        Grab.OnEnterCollision += HandleGrabInput;
        Input.OnEnterCollision -= HandleInput;
    }

    private void HandleOutput(Rigidbody @object)
    {
        @object.constraints = RigidbodyConstraints.None;
        @object.transform.parent = null;

        Animator.Play("Idle");
        Grab.OnEnterCollision -= HandleGrabInput;
        Input.OnEnterCollision += HandleInput;
    }

    private void HandleGrabInput(Rigidbody @object)
    {
        @object.constraints = RigidbodyConstraints.FreezeAll;
        @object.transform.parent = GrabTransform;
        @object.transform.localPosition = new Vector3(0.00225f, 0, 0);
        @object.transform.localRotation = Quaternion.Euler(Vector3.zero);

        Animator.Play(_pendingProcess ? "GrabOutput" : "Grab");
    }

    private void HandleCNCStart()
    {
        _pendingProcess = true;
        Animator.Play("Idle");
    }

    private void HandleCNCEnd()
    {
        Animator.Play("Output");
    }
}
