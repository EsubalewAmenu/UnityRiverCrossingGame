namespace RiverCrossing.Levels
{
    public enum RiverBank { Left, Right }
    public enum CrossingPhase { AwaitingBoarding, Boarding, Aboard, Crossing, Arrived, Disembarking, Completed }

    /// <summary>Pure crossing rules, independent of Unity, animation and UI. Invalid/repeated actions do nothing.</summary>
    public sealed class CrossingSession
    {
        public CrossingPhase Phase { get; private set; } = CrossingPhase.AwaitingBoarding;
        public RiverBank BoatBank { get; private set; } = RiverBank.Left;
        public RiverBank TravellerBank { get; private set; } = RiverBank.Left;
        public bool IsAboard { get; private set; }
        public int Crossings { get; private set; }

        public bool TryBoard()
        {
            if (Phase != CrossingPhase.AwaitingBoarding || BoatBank != TravellerBank) return false;
            Phase = CrossingPhase.Boarding;
            return true;
        }
        public bool FinishBoarding()
        {
            if (Phase != CrossingPhase.Boarding) return false;
            IsAboard = true; Phase = CrossingPhase.Aboard; return true;
        }
        public bool TryCross()
        {
            if (Phase != CrossingPhase.Aboard || !IsAboard) return false;
            Phase = CrossingPhase.Crossing; return true;
        }
        public bool FinishCrossing()
        {
            if (Phase != CrossingPhase.Crossing) return false;
            BoatBank = BoatBank == RiverBank.Left ? RiverBank.Right : RiverBank.Left;
            Crossings++; Phase = CrossingPhase.Arrived; return true;
        }
        public bool TryDisembark()
        {
            if (Phase != CrossingPhase.Arrived || !IsAboard) return false;
            Phase = CrossingPhase.Disembarking; return true;
        }
        public bool FinishDisembarking()
        {
            if (Phase != CrossingPhase.Disembarking) return false;
            IsAboard = false; TravellerBank = BoatBank; Phase = CrossingPhase.Completed; return true;
        }
        public void Reset()
        {
            Phase = CrossingPhase.AwaitingBoarding;
            BoatBank = TravellerBank = RiverBank.Left;
            IsAboard = false; Crossings = 0;
        }
    }
}
