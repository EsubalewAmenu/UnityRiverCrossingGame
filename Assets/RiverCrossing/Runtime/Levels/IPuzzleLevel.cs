namespace RiverCrossing.Levels
{
    /// <summary>Presentation contract shared by puzzles with different rules and boat crews.</summary>
    public interface IPuzzleLevel
    {
        CrossingLevelDefinition Definition { get; }
        PuzzlePhase Phase { get; }
        int DeliveredCount { get; }
        int PassengerCount { get; }
        int Crossings { get; }
        float Progress { get; }
        bool Paused { get; }
        bool CanGo { get; }
        bool CanUndo { get; }
        bool HasNextLevel { get; }
        string CounterNoun { get; }
        string FailureReason { get; }
        string FailureAdvice { get; }
        string CompletionCopy { get; }
        string CapacityCopy { get; }
        string[] RuleCopy { get; }
        string[] HelpCopy { get; }
        void PrimaryAction();
        void SetPaused(bool value);
        void Undo();
        void Restart();
        void GoToMenu();
        void GoToNextLevel();
    }
}
