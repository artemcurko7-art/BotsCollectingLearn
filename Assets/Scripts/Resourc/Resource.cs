using System;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Resource : MonoBehaviour
{
    public event Action<Resource> Taked;

    public void Initialize(Vector3 position)
    {
        transform.position = position;
    }

    public void Take() =>
        Taked?.Invoke(this);
}
