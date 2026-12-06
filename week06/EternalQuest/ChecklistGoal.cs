public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _bonusPoints;
    private int _completedCount;

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonusPoints)
        : this(name, description, points, targetCount, bonusPoints, 0)
    {
    }

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonusPoints, int completedCount)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _bonusPoints = bonusPoints;
        _completedCount = completedCount;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _completedCount++;

        if (IsComplete())
        {
            return GetPoints() + _bonusPoints;
        }

        return GetPoints();
    }

    public override bool IsComplete()
    {
        return _completedCount >= _targetCount;
    }

    public override string GetDetailsString()
    {
        string checkbox = IsComplete() ? "X" : " ";
        return $"[{checkbox}] {GetName()} ({GetDescription()}) -- Completed {_completedCount}/{_targetCount} times";
    }

    public override string GetSaveString()
    {
        return $"Checklist|{GetName()}|{GetDescription()}|{GetPoints()}|{_targetCount}|{_bonusPoints}|{_completedCount}";
    }
}
