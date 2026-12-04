// Extra: The player levels up every 500 points and gets a message upon leveling up. The level is calculated from the saved score.
class Program
{
    static void Main()
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
