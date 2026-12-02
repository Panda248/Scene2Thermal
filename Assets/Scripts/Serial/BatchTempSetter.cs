using System.Collections.Generic;
using UnityEngine;

public class BatchTempSetter : MonoBehaviour
{
    public List<ThermObject> thermObjects;
    public float temperature;
    
    public void SetTemperature()
    {
        foreach (ThermObject thermObject in thermObjects)
        {
            thermObject.temperature = temperature;
        }
    }
}
