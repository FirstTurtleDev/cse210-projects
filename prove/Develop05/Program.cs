static class Program
{
    static void Main()
    {
        // Creativity: So for creativity, every player will start at level 1 and gain points progressively
        // The menu shows the points to the next level.
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
