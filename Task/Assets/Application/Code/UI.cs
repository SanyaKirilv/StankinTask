using UnityEngine;
using UnityExtensions.UI;

public class UI : MonoBehaviour
{
    public TextElement Parsed;
    private MachineValue Value => DATA.Ref.Value.cnc_machine;

    private void OnEnable()
    {
        DATA.OnValueLoaded += UpdateUI;
    }

    private void OnDisable()
    {
        DATA.OnValueLoaded -= UpdateUI;
    }

    private void UpdateUI()
    {
        string output =
            @$"ID: {Value.machine_id}
Name: {Value.model}

Axis:
  X: {Value.axes.x.ToString()}
  Y: {Value.axes.y.ToString()}
  Z: {Value.axes.z.ToString()}
  A: {Value.axes.a.ToString()}
  C: {Value.axes.c.ToString()}

Spindle: {Value.spindle.ToString()}
Tool: {Value.tool_changer.ToString()}

Zero: {string.Format("x: {0:F2}, y: {1:F2}, z: {2:F2}", Value.workpiece_zero.x, Value.workpiece_zero.y, Value.workpiece_zero.z)}

TimeStamp: {Value.timestamp.ToString("HH:mm:ss dd.MM.yyyy")}
Status: {Value.status}";

        Parsed.SetText(output);
    }
}
