using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private Warehouse _warehouse;
    [SerializeField] private ServiceResources _serviceResources;
    [SerializeField] private Scanning _scanning;
    [SerializeField] private Sender _senders;
    [SerializeField] private List<Unit> _units;
    [SerializeField] private float _delaySendUnits;

    private void Start()
    {
        StartCoroutine(_senders.Send(_serviceResources, _scanning, _units, _delaySendUnits));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.TryGetComponent<Unit>(out Unit unit))
        {
            TakeResource(unit.GiveResource());
            unit.MarkFree();
        }
    }

    private void TakeResource(Resource resource)
    {
        resource.Take();
        resource.transform.parent = transform.parent;
        _serviceResources.RemoveBusyResources(resource);
        _warehouse.Add(resource);
    }
}
