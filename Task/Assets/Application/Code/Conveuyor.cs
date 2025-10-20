using System.Collections.Generic;
using UnityEngine;

public class Conveyor : MonoBehaviour
{
    [Header("Conveyor Settings")]
    public float Speed = 2f;
    public float InclineAngle = 0f;

    public List<Rigidbody> Rigidbodies = new List<Rigidbody>();

    private Vector3 _direction;

    private void Start()
    {
        Vector3 localDirection = Quaternion.Euler(-InclineAngle, 0, 0) * Vector3.forward;
        _direction = transform.TransformDirection(localDirection).normalized;
    }

    private void FixedUpdate()
    {
        Vector3 move = _direction * Speed * Time.fixedDeltaTime;

        foreach (Rigidbody rb in Rigidbodies)
        {
            rb.MovePosition(rb.position + move);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.rigidbody != null && !Rigidbodies.Contains(collision.rigidbody))
        {
            Rigidbodies.Add(collision.rigidbody);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.rigidbody != null)
        {
            Rigidbodies.Remove(collision.rigidbody);
        }
    }
}
