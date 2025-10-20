using System;
using UnityEngine;

[Serializable]
public class MachineValue
{
    public string machine_id;
    public string model;
    public AxisValue axes;
    public SpindleValue spindle;
    public ToolChanger tool_changer;
    public Vector3 workpiece_zero;
    public DateTime timestamp;
    public MachineState status;
}
