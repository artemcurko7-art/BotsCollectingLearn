using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private Warehouse _warehouse;
    [SerializeField] private Scanning _scanning;
    [SerializeField] private Senders _senders;
    [SerializeField] private List<Unit> _units;
    [SerializeField] private float _delaySendUnits;

    private void Start()
    {
        StartCoroutine(_senders.Send(_delaySendUnits, _scanning, _units));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.TryGetComponent<Unit>(out Unit unit))
        {
            TakeResource(unit.GiveResource());
            unit.ChangeCondition();
        }
    }

    private void TakeResource(Resource resource)
    {
        resource.Take();
        resource.ChangeConditionSend();
        resource.transform.parent = transform.parent;
        _warehouse.Add(resource);
    }
}
