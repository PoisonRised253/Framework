using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

public class OverrideFloat
{
    public OverrideFloat(float _defaultValue)
    {
        DefaultValue = _defaultValue;
    }
    private readonly float DefaultValue;
    public bool isOverride { get; private set; }
    public float Value { get; private set; }
    public void Override(bool shouldOverride, float? OverrideValue)
    {
        if (shouldOverride && OverrideValue != null)
        {
            isOverride = true;
            Value = (float)OverrideValue;
            return;
        }

        if (!shouldOverride)
        {
            isOverride = false;
            Value = DefaultValue;
            return;
        }
    }

    public async Task OverrideTimed(int milisec, float OverrideValue)
    {
        Debug.Log("overided");
        isOverride = true;
        Value = OverrideValue;
        await Task.Delay(milisec);
        Value = DefaultValue;
        isOverride = false;
        Debug.Log("unoverided");
        return;
    }
}

public class OverrideInt
{
    public OverrideInt(int _defaultValue)
    {
        DefaultValue = _defaultValue;
    }
    private readonly int DefaultValue;
    public bool isOverride { get; private set; }
    public int Value { get; private set; }
    public void Override(bool shouldOverride, int? OverrideValue)
    {
        if (shouldOverride && OverrideValue != null)
        {
            isOverride = true;
            Value = (int)OverrideValue;
            return;
        }

        if (!shouldOverride)
        {
            isOverride = false;
            Value = DefaultValue;
            return;
        }
    }

    public async Task OverrideTimed(int milisec, int OverrideValue)
    {
        Value = OverrideValue;
        await Task.Delay(milisec);
        Value = DefaultValue;
        return;
    }
}

public class OverrideVector2
{
    public OverrideVector2(Vector2 _defaultValue)
    {
        DefaultValue = _defaultValue;
    }
    private readonly Vector2 DefaultValue;
    public bool isOverride { get; private set; }
    public Vector2 Value { get; private set; }
    public void Override(bool shouldOverride, Vector2? OverrideValue)
    {
        if (shouldOverride && OverrideValue != null)
        {
            isOverride = true;
            Value = (Vector2)OverrideValue;
            return;
        }

        if (!shouldOverride)
        {
            isOverride = false;
            Value = DefaultValue;
            return;
        }
    }

    public async Task OverrideTimed(int milisec, Vector2 OverrideValue)
    {
        isOverride = true;
        Value = OverrideValue;
        await Task.Delay(milisec);
        Value = DefaultValue;
        isOverride = false;
        return;
    }
}

public class OverrideVector3
{
    public OverrideVector3(Vector3 _defaultValue)
    {
        DefaultValue = _defaultValue;
    }
    private readonly Vector3 DefaultValue;
    public bool isOverride { get; private set; }
    public Vector3 Value { get; private set; }
    public void Override(bool shouldOverride, Vector3? OverrideValue)
    {
        if (shouldOverride && OverrideValue != null)
        {
            isOverride = true;
            Value = (Vector3)OverrideValue;
            return;
        }

        if (!shouldOverride)
        {
            isOverride = false;
            Value = DefaultValue;
            return;
        }
    }

    public async Task OverrideTimed(int milisec, Vector3 OverrideValue)
    {
        isOverride = true;
        Value = OverrideValue;
        await Task.Delay(milisec);
        Value = DefaultValue;
        isOverride = false;
        return;
    }
}

public class OverrideBool
{
    public OverrideBool(bool _defaultValue)
    {
        DefaultValue = _defaultValue;
    }
    private readonly bool DefaultValue;
    public bool isOverride { get; private set; }
    public bool Value { get; private set; }
    public void Override(bool shouldOverride, bool? OverrideValue)
    {
        if (shouldOverride && OverrideValue != null)
        {
            isOverride = true;
            Value = (bool)OverrideValue;
            return;
        }

        if (!shouldOverride)
        {
            isOverride = false;
            Value = DefaultValue;
            return;
        }
    }

    public async Task OverrideTimed(int milisec, bool OverrideValue)
    {
        Debug.Log("overided");
        isOverride = true;
        Value = OverrideValue;
        await Task.Delay(milisec);
        Value = DefaultValue;
        isOverride = false;
        Debug.Log("unoverided");
        return;
    }
}