using UnityEngine;

public class HandThermObject : ThermObject
{
    public bool returnToBodyTemp;
    public bool enableAmbientHeating;
    public float mappedTemperature { get; private set; }
    public static float minDistance = 5f;
    public static float celsiusPerSecond = 1f;
    private float rampDuration, peakTemp;
    public bool sendRamp = false;
    public float rampRate {get; private set; }

    public float range = 24f;
    public float squish = 1.3f;

    public void OnValidate()
    {
        conductivity = 0.3f;
        //mass = 1f;
        specificHeat = 4.814f;
    }
    public float CalulateWeightedTemperatureDelta()
    {

        ThermResolver resolver = ThermResolver.Instance();
        float weightedDelta = returnToBodyTemp ? 37f - temperature : resolver.ambientTemperature - temperature;

        if (resolver.graph.thermObjects.Count <= 1)
        {
            return weightedDelta;
        }
        int consideredObjects = 0;
        foreach (ThermObject thermObject in resolver.graph.thermObjects)
        {
            float distance = (transform.position - thermObject.transform.position).sqrMagnitude;
            distance *= distance;
            if (!(thermObject is HandThermObject) && distance < minDistance * minDistance)
            {
                weightedDelta += (thermObject.temperature - temperature) / (distance + 1.2f);
                consideredObjects++;
            }
        }
        //Debug.Log(weightedDelta);
        //Debug.Log(weightedDelta / (consideredObjects + 1));
        return weightedDelta / (consideredObjects + 1);
    }

    public override void UpdateTemperature()
    {
        if (!ThermResolver.Instance().graph.HasEdge(this) && enableAmbientHeating)
        {
            float delta = CalulateWeightedTemperatureDelta();
            ApplyHeatFlow(delta * conductivity * 0.01f);
        }
        base.UpdateTemperature();
        MapDelta();
    }

    private void Update()
    {
        if (rampDuration > 0)
        {
            rampDuration -= Time.deltaTime;
        }
    }
    protected override void OnThermalEdgeCreated(ThermObject other)
    {

    }
    public void SetTargetFunction()
    {

    }

    public void MapDelta()
    {
        float newDelta = temperatureDelta / Time.fixedDeltaTime;
        //float mappedDelta = Mathf.Sign(lastTemperatureDelta) * (-(numerator / (x - xOffset)) + yOffset);

        //V2 Sigmoid (a / (1 + e^-(bx))) - a/2
        // a  = range, b = 1 / period or horizontal squish

        float mappedDelta = (range / (1 + Mathf.Exp(-squish * newDelta))) - (range * 0.5f);
        //Debug.Log("X: " + x);
        //Debug.Log($"mappedDelta: {mappedDelta}");
        // V1 linear map 
        //float mappedDelta = Mathf.Clamp(lastTemperatureDelta / Time.fixedDeltaTime, -10f, 10f) * 1.2f;

        float newMappedTemperature = mappedDelta + 32f;
        if ((Mathf.Sign(temperatureDelta) != 0 && Mathf.Sign(lastTemperatureDelta) == -Mathf.Sign(temperatureDelta)) || 
            Mathf.Abs(temperatureDelta) > Mathf.Abs(lastTemperatureDelta))
        {
            rampDuration = Mathf.Abs(newMappedTemperature - mappedTemperature) / celsiusPerSecond;
            Debug.Log($"lastDelta: {lastTemperatureDelta} curDelta: {temperatureDelta}");
            Debug.Log($"lastMapped: {mappedTemperature} newMapped: {newMappedTemperature}");
            Debug.Log($"Holding for {rampDuration} seconds");
            mappedTemperature = newMappedTemperature;

        }
        else if(rampDuration <= 0)
        {
            mappedTemperature = mappedDelta + 32f;
        }
    }

    public float GetData()
    {
        //MapDelta();
        return mappedTemperature;
        //return lastTemperatureDelta * 1000.0f;
    }

    //public float GetSensedTemperature()
    //{
    //    if(ThermResolver.Instance().graph.HasEdge(this))
    //    {
    //        return temperature;
    //    }
    //    else
    //    {
    //        return CalulateWeightedTemperatureAverage();
    //    }
    //}

}