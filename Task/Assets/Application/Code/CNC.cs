using UnityEngine;
using UnityExtensions.UI;

public class CNC : MonoBehaviour
{
    [Header("Colors")]
    public Color XColor;
    public Color YColor;
    public Color ZColor;

    [Header("Max")]
    public LineRenderer XMax;
    public LineRenderer YMax;
    public LineRenderer ZMax;

    [Header("Max")]
    public LineRenderer XMin;
    public LineRenderer YMin;
    public LineRenderer ZMin;

    [Header("Current")]
    public LineRenderer XCurr;
    public LineRenderer YCurr;
    public LineRenderer ZCurr;

    [Header("Zero")]
    public Transform Zero;

    private MachineValue Value => DATA.Ref.Value.cnc_machine;

    private void OnEnable()
    {
        DATA.OnValueLoaded += UpdateCNC;
    }

    private void OnDisable()
    {
        DATA.OnValueLoaded -= UpdateCNC;
    }

    private void UpdateCNC()
    {
        SetField();
    }

    private void SetField()
    {
        SetMin();
        SetMax();
        SetCurrent();
        SetZero();
    }

    private void SetMax()
    {
        SetFieldAxisX(XMax);
        SetFieldAxisY(YMax);
        SetFieldAxisZ(ZMax);

        void SetFieldAxisX(LineRenderer lineRenderer)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = XColor;
            lineRenderer.endColor = XColor;
            SetFieldAxis(lineRenderer, Value.axes.x.Min, 0, Value.axes.y.Max);
            SetFieldAxis(lineRenderer, Value.axes.x.Max, 0, Value.axes.y.Max);
        }

        void SetFieldAxisY(LineRenderer lineRenderer)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = YColor;
            lineRenderer.endColor = YColor;
            SetFieldAxis(lineRenderer, Value.axes.x.Max, 0, Value.axes.y.Min);
            SetFieldAxis(lineRenderer, Value.axes.x.Max, 0, Value.axes.y.Max);
        }

        void SetFieldAxisZ(LineRenderer lineRenderer)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = ZColor;
            lineRenderer.endColor = ZColor;
            SetFieldAxis(lineRenderer, Value.axes.x.Max, Value.axes.z.Min, Value.axes.y.Max);
            SetFieldAxis(lineRenderer, Value.axes.x.Max, Value.axes.z.Max, Value.axes.y.Max);
        }
    }

    private void SetMin()
    {
        SetFieldAxisX(XMin);
        SetFieldAxisY(YMin);
        SetFieldAxisZ(ZMin);

        void SetFieldAxisX(LineRenderer lineRenderer)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = XColor / 2;
            lineRenderer.endColor = XColor / 2;
            SetFieldAxis(lineRenderer, Value.axes.x.Min, 0, Value.axes.y.Min);
            SetFieldAxis(lineRenderer, Value.axes.x.Max, 0, Value.axes.y.Min);
        }

        void SetFieldAxisY(LineRenderer lineRenderer)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = YColor / 2;
            lineRenderer.endColor = YColor / 2;
            SetFieldAxis(lineRenderer, Value.axes.x.Min, 0, Value.axes.y.Min);
            SetFieldAxis(lineRenderer, Value.axes.x.Min, 0, Value.axes.y.Max);
        }

        void SetFieldAxisZ(LineRenderer lineRenderer)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = ZColor / 2;
            lineRenderer.endColor = ZColor / 2;
            SetFieldAxis(lineRenderer, Value.axes.x.Min, Value.axes.z.Min, Value.axes.y.Min);
            SetFieldAxis(lineRenderer, Value.axes.x.Min, Value.axes.z.Max, Value.axes.y.Min);
        }
    }

    private void SetCurrent()
    {
        SetFieldAxisX(XCurr);
        SetFieldAxisY(YCurr);
        SetFieldAxisZ(ZCurr);

        void SetFieldAxisX(LineRenderer lineRenderer)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = XColor;
            lineRenderer.endColor = XColor;
            SetFieldAxis(lineRenderer, Value.axes.x.Min, 0, Value.axes.y.Curr);
            SetFieldAxis(lineRenderer, Value.axes.x.Curr, 0, Value.axes.y.Curr);
        }

        void SetFieldAxisY(LineRenderer lineRenderer)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = YColor;
            lineRenderer.endColor = YColor;
            SetFieldAxis(lineRenderer, Value.axes.x.Curr, 0, Value.axes.y.Min);
            SetFieldAxis(lineRenderer, Value.axes.x.Curr, 0, Value.axes.y.Curr);
        }

        void SetFieldAxisZ(LineRenderer lineRenderer)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = ZColor;
            lineRenderer.endColor = ZColor;
            SetFieldAxis(lineRenderer, Value.axes.x.Curr, Value.axes.z.Min, Value.axes.y.Curr);
            SetFieldAxis(lineRenderer, Value.axes.x.Curr, Value.axes.z.Curr, Value.axes.y.Curr);
        }
    }

    private void SetZero()
    {
        Zero.localPosition = Value.workpiece_zero;
    }

    private void SetFieldAxis(LineRenderer lineRenderer, float x, float y, float z)
    {
        Vector3 pos = new Vector3(x, y, z);
        lineRenderer.positionCount++;
        lineRenderer.SetPosition(lineRenderer.positionCount - 1, pos);
    }
}
