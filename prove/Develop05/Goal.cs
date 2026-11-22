abstract class Goal
{
    private readonly string _shortName;
    private readonly string _description;
    private readonly int _points;

    protected Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _shortName;
    }

    protected int GetPoints()
    {
        return _points;
    }

    public virtual string GetDetailsString()
    {
        string checkmark = IsComplete() ? "X" : " ";
        return $"[{checkmark}] {_shortName} ({_description})";
    }

    protected string GetSavedFields()
    {
        return $"{_shortName}\t{_description}\t{_points}";
    }

    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation();
}
