using System;

[Serializable]
public class SpindleValue
{
    public int position;
    public int speed;
    public string units;

    public override string ToString()
    {
        return $"position {position} {units}, speed {speed} {units}";
    }
}
