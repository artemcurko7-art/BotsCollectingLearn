using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ServiceResources : MonoBehaviour
{
    [SerializeField] private Sender _sender;

    private List<Resource> _resources = new List<Resource>();
    private List<Resource> _busyResources = new List<Resource>();

    public List<Resource> BusyResources => _busyResources.ToList();

    private void OnEnable() =>
        _sender.ScanningResourcesChanged += ChangeAmountResources;

    private void OnDisable() =>
        _sender.ScanningResourcesChanged -= ChangeAmountResources;

    private void ChangeAmountResources(List<Resource> resources) =>
        _resources = resources;

    public void AddBusyResources(Resource resource) =>
        _busyResources.Add(resource);

    public void RemoveBusyResources(Resource resource) =>
        _busyResources.Remove(resource);
}
