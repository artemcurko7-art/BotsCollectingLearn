using System.Collections.Generic;
using UnityEngine;

public class Scanning : MonoBehaviour
{
    [SerializeField] private float _radius;

    private Collider[] _colliders = new Collider[32];

    public List<Resource> GetFoundResources()
    {
        List<Resource> resources = new List<Resource>();

        int size = Physics.OverlapSphereNonAlloc(transform.position, _radius, _colliders);

        for (int i = 0; i < size; i++)
        {
            if (_colliders[i].TryGetComponent<Resource>(out Resource resource))
            {
                resources.Add(resource);
            }
        }

        return resources;
    }
}