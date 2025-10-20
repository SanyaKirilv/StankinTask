using System;

[Serializable]
public class OneAxisValue
{
    public float min_position;
    public float max_position;
    public float current_position;
    public string units;

    public float Min => min_position / 100f;
    public float Max => max_position / 100f;
    public float Curr => current_position / 100f;

    public override string ToString()
    {
        return $"min {min_position} {units}, max {max_position} {units}, current {current_position} {units}";
    }
}
