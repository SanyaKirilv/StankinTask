using System;

[Serializable]
public class ToolChanger
{
    public int maccurrent_toolhine_id;
    public PositionState position;

    public override string ToString()
    {
        return $"id {maccurrent_toolhine_id}, position {position}";
    }
}
