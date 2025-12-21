using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Sender : MonoBehaviour
{
    public event Action<List<Resource>> ScanningResourcesChanged;

    public IEnumerator Send(ServiceResources serviceResources, Scanning scanning, List<Unit> units, float delaySendUnits)
    {
        List<Resource> foundResources = new List<Resource>();

        var wait = new WaitForSeconds(delaySendUnits);

        while (enabled)
        {
            yield return wait;

            foundResources = scanning.GetFoundResources();
            ScanningResourcesChanged?.Invoke(foundResources);

            if (foundResources.Count > 0)
            {
                for (int i = 0; i < units.Count; i++)
                {
                    int index = Random.Range(0, foundResources.Count);

                    if (units[i].IsBusy == false && IsFreeResource(serviceResources, foundResources[index]))
                    {
                        units[i].Initialize(transform.position, foundResources[index].transform.position);
                        serviceResources.AddBusyResources(foundResources[index]);
                    }
                }
            }

            yield return null;
        }
    }

    private bool IsFreeResource(ServiceResources serviceResources, Resource resource)
    {
        for (int i = 0; i < serviceResources.BusyResources.Count; i++)
        {
            if (serviceResources.BusyResources[i] == resource)
                return false;
        }

        return true;
    }
}
