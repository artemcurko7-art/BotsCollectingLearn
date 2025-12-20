using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Senders : MonoBehaviour
{
    public IEnumerator Send(float delaySendUnits, Scanning scanning, List<Unit> units)
    {
        List<Resource> foundResources = new List<Resource>();

        var wait = new WaitForSeconds(delaySendUnits);

        while (enabled)
        {
            yield return wait;

            foundResources = scanning.GetFoundResources();

            if (foundResources.Count > 0)
            {
                for (int i = 0; i < units.Count; i++)
                {
                    int index = Random.Range(0, foundResources.Count);

                    if (units[i].CanBusy == false && foundResources[index].CanBaseSend == false)
                    {
                        units[i].Initialize(transform.position, foundResources[index].transform.position);
                        foundResources[index].ChangeConditionSend();
                    }
                }
            }

            yield return null;
        }
    }
}
