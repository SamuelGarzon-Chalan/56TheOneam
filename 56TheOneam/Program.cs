
class GameManager
{
   
    private static GameManager instance;

   
    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GameManager();
            }
            return instance;
        }
    }

  
    private GameManager()
    {
        PlayerScore = 0;
        CurrentLevel = 1;
    }
    public int PlayerScore { get; private set; }
    public int CurrentLevel { get; private set; }

    public void AddScore(int amount)
    {
        PlayerScore += amount;
        Console.WriteLine($"Score increased by {amount}");
        Console.WriteLine($"Current Score: {PlayerScore}");
    }

    public void NextLevel()
    {
        CurrentLevel++;
        Console.WriteLine("Level advanced!");
        Console.WriteLine($"Current Level: {CurrentLevel}");
    }

    class Program
    {
        static void Main()
        {
            GameManager.Instance.AddScore(100);
            GameManager.Instance.NextLevel();
        }
    }
}