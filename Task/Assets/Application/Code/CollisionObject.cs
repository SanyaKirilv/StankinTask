using System;
using UnityEngine;

public class CollisionObject : MonoBehaviour
{
    public event Action<Rigidbody> OnEnterCollision;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.rigidbody != null)
        {
            OnEnterCollision?.Invoke(collision.rigidbody);
        }
    }
}
