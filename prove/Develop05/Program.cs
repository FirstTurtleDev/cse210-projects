static class Program
{
    static void Main()
    {
        // Creativity: The player starts at level 1 and gains a level
        // every 500 points. The menu shows the points to the next level.
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
