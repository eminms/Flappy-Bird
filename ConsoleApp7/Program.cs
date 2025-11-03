namespace FlappyBirdConsole
{
    public class FlappyGame
    {
        
        private const int GameWidth = 60;
        private const int GameHeight = 20;

       
        private const char BirdChar = '@';
        private int birdX;
        private int birdY;
        private int birdVelocity; // Yuxarı/aşağı hərəkət sürəti

        
        private const char PipeChar = '#';
        private readonly List<(int x, int yGapStart, int yGapEnd)> pipes = new List<(int x, int yGapStart, int yGapEnd)>();
        private const int PipeGapSize = 6; 
        private const int PipeSpawnRate = 15; 

        private int score;
        private bool isRunning;
        private readonly Random random = new Random();
        private int frameCounter; 

        private const int GameSpeed = 100;

        public FlappyGame()
        {
            Console.SetWindowSize(GameWidth + 5, GameHeight + 2);
            Console.SetBufferSize(GameWidth + 5, GameHeight + 2);
            Console.CursorVisible = false;
            Console.Title = "Flappy Bird ";
        }

        private void InitializeGame()
        {
            birdX = 10;
            birdY = GameHeight / 2;
            birdVelocity = 0;
            score = 0;
            isRunning = true;
            pipes.Clear();
            frameCounter = 0;
        }

        private void DrawGame()
        {
            Console.Clear();
            Console.SetCursorPosition(birdX, birdY);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(BirdChar);

            Console.ForegroundColor = ConsoleColor.Green;
            foreach (var pipe in pipes)
            {
                for (int y = 0; y < GameHeight; y++)
                {
                    if (y < pipe.yGapStart || y > pipe.yGapEnd)
                    {
                        if (pipe.x >= 0 && pipe.x < GameWidth)
                        {
                            Console.SetCursorPosition(pipe.x, y);
                            Console.Write(PipeChar);
                        }
                    }
                }
            }

            Console.SetCursorPosition(GameWidth - 10, 0);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"Score: {score}");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            for (int x = 0; x < GameWidth; x++)
            {
                Console.SetCursorPosition(x, GameHeight - 1);
                Console.Write('=');
            }
        }

        private void UpdateGame()
        {
            birdY += birdVelocity;
            birdVelocity++; 

            for (int i = 0; i < pipes.Count; i++)
            {
                var (x, ygs, yge) = pipes[i];
                pipes[i] = (x - 1, ygs, yge); 
            }

            pipes.RemoveAll(p => p.x < 0);

            // Yeni boru yarat
            frameCounter++;
            if (frameCounter >= PipeSpawnRate)
            {
                CreateNewPipe();
                frameCounter = 0;
            }


            foreach (var pipe in pipes.ToList()) 
            {
                if (pipe.x == birdX - 1) 
                {
                    score++;
                }
            }
        }

        private void CreateNewPipe()
        {
            int gapYStart = random.Next(1, GameHeight - PipeGapSize - 1);
            int gapYEnd = gapYStart + PipeGapSize;

            pipes.Add((GameWidth - 1, gapYStart, gapYEnd));
        }

        private void CheckCollision()
        {
            if (birdY >= GameHeight - 1 || birdY < 0)
            {
                isRunning = false;
                return;
            }

            foreach (var pipe in pipes)
            {
                if (birdX == pipe.x)
                {
                    if (birdY < pipe.yGapStart || birdY > pipe.yGapEnd)
                    {
                        isRunning = false; 
                        return;
                    }
                }
            }
        }

        private void HandleInput()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true); 

                if (key.Key == ConsoleKey.Spacebar)
                {
                    birdVelocity = -2;
                }
                else if (key.Key == ConsoleKey.Escape)
                {
                    isRunning = false;
                }
            }
        }

        public void Start()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("-- FLAPPY BIRD  --");
            Console.WriteLine("\nBoşluq (Spacebar) düymesi ile yuxarı uç.");
            Console.WriteLine("\nBaşlamaq üçün Enter düymesine bas.");
            Console.ReadKey(true);

            InitializeGame(); 

            while (isRunning)
            {
                HandleInput();
                UpdateGame();
                CheckCollision();
                DrawGame();
                Thread.Sleep(GameSpeed);
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n****************************");
            Console.WriteLine("*** OYUN BITDI! ***");
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Final Score: {score}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nYeniden oynamaq üçün 'r', çıxmaq üçün başqa bir düymeye bas.");

            ConsoleKeyInfo choice = Console.ReadKey(true);
            if (choice.Key == ConsoleKey.R)
            {
                Start(); 
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            FlappyGame game = new FlappyGame();
            game.Start();
        }
    }
}