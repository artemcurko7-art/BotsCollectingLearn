using System;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Resource : MonoBehaviour
{
    public event Action<Resource> Taked;

    public bool CanBaseSend { get; private set; }

    public void Initialize(Vector3 position)
    {
        transform.position = position;
    }

    public void ResetSettings()
    {
        transform.GetComponent<Collider>().enabled = true;
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }

    public void Take() =>
        Taked?.Invoke(this);

    public void ChangeConditionSend()
    {
        if (CanBaseSend)
            CanBaseSend = false;
        else
            CanBaseSend = true;
    }
}
