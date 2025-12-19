using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private Scanning _scanning;
    [SerializeField] private List<Unit> _units;

    private List<Resource> _resources = new List<Resource>();

    private void Start()
    {
        Send();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.TryGetComponent<Unit>(out Unit unit))
        {
            TakeResource(unit.GiveResource());
        }
    }

    private void TakeResource(Resource resource)
    {
        Debug.Log($"Получен ресурс: {resource.name}");
    }

    private void Send()
    {
        _scanning.Scan(_resources);

        _units[0].Initialize(transform.position, _resources[0].transform.position);
    }
}
