using System;
using System.Collections.Generic;
using UnityEngine;

public class Warehouse : MonoBehaviour
{
    private List<Resource> _resources = new List<Resource>();

    public event Action<List<Resource>> Changed;

    public void Add(Resource resource)
    {
        _resources.Add(resource);
        Changed?.Invoke(_resources);
    }
}
