using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

namespace FlappyBirdConsole
{
    public class FlappyGame
    {
        // Oyun sahəsinin ölçüləri
        private const int GameWidth = 60;
        private const int GameHeight = 20;

        // Quşun xarakteristikası
        private const char BirdChar = '@';
        private int birdX;
        private int birdY;
        private int birdVelocity; // Yuxarı/aşağı hərəkət sürəti

        // Borular
        private const char PipeChar = '#';
        private readonly List<(int x, int yGapStart, int yGapEnd)> pipes = new List<(int x, int yGapStart, int yGapEnd)>();
        private const int PipeGapSize = 6; // Borular arasındakı boşluq ölçüsü
        private const int PipeSpawnRate = 15; // Hər neçə frame-dən bir yeni boru yaransın (dəyər kiçik olduqca daha sıx)

        // Oyunun vəziyyəti
        private int score;
        private bool isRunning;
        private readonly Random random = new Random();
        private int frameCounter; // Boru yaratmaq üçün sayğac

        // Oyun sürəti
        private const int GameSpeed = 100; // Milisaniyə yubanma (nə qədər az olsa, o qədər sürətli)

        public FlappyGame()
        {
            // Konsol ayarları
            Console.SetWindowSize(GameWidth + 5, GameHeight + 2);
            Console.SetBufferSize(GameWidth + 5, GameHeight + 2);
            Console.CursorVisible = false;
            Console.Title = "Flappy Bird (Console Edition)";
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

            // Quşu çək
            Console.SetCursorPosition(birdX, birdY);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(BirdChar);

            // Boruları çək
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

            // Hesabı çək
            Console.SetCursorPosition(GameWidth - 10, 0);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"Score: {score}");

            // Yer sərhəddini çək (sadəlik üçün)
            Console.ForegroundColor = ConsoleColor.DarkGray;
            for (int x = 0; x < GameWidth; x++)
            {
                Console.SetCursorPosition(x, GameHeight - 1);
                Console.Write('=');
            }
        }

        private void UpdateGame()
        {
            // Quşun hərəkəti (cazibə qüvvəsi)
            birdY += birdVelocity;
            birdVelocity++; // Hər frame-də sürət artır (aşağı sürət)

            // Boruların hərəkəti
            for (int i = 0; i < pipes.Count; i++)
            {
                var (x, ygs, yge) = pipes[i];
                pipes[i] = (x - 1, ygs, yge); // Boruları sola sürüşdür
            }

            // Ekrandan çıxan boruları sil
            pipes.RemoveAll(p => p.x < 0);

            // Yeni boru yarat
            frameCounter++;
            if (frameCounter >= PipeSpawnRate)
            {
                CreateNewPipe();
                frameCounter = 0;
            }

            // Balı hesabla
            // Quş boru ilə eyni x-də olduqda və onu keçdikdə
            foreach (var pipe in pipes.ToList()) // ToList() istifadə edirik ki, dövr edərkən silə bilək
            {
                if (pipe.x == birdX - 1) // Boru quşu keçibsə
                {
                    score++;
                    // Artıq bu boruya görə bal verildiyini qeyd edə bilərik
                    // Və ya sadəcə birdəfəlik bal verdiyini fərz edirik.
                }
            }
        }

        private void CreateNewPipe()
        {
            // Borunun yuxarı hissəsinin bitdiyi yer
            int gapYStart = random.Next(1, GameHeight - PipeGapSize - 1);
            int gapYEnd = gapYStart + PipeGapSize;

            pipes.Add((GameWidth - 1, gapYStart, gapYEnd));
        }

        private void CheckCollision()
        {
            // Yerə dəymə
            if (birdY >= GameHeight - 1 || birdY < 0)
            {
                isRunning = false;
                return;
            }

            // Borulara dəymə
            foreach (var pipe in pipes)
            {
                // Quş boru ilə eyni X koordinatındadırsa
                if (birdX == pipe.x)
                {
                    // Quş borunun yuxarı hissəsinə və ya aşağı hissəsinə dəyib?
                    if (birdY < pipe.yGapStart || birdY > pipe.yGapEnd)
                    {
                        isRunning = false; // Toqquşma
                        return;
                    }
                }
            }
        }

        private void HandleInput()
        {
            // Console.KeyAvailable - bu funksiya gözləmədən düymə sıxılıb-sıxılmadığını yoxlayır.
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true); // Düyməni oxu, konsolda göstərmə

                if (key.Key == ConsoleKey.Spacebar)
                {
                    birdVelocity = -2; // Yuxarı "uçma" sürəti (mənfi dəyər yuxarı hərəkət edir)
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
            Console.WriteLine("== FLAPPY BIRD (Console Edition) ==");
            Console.WriteLine("\nBoşluq (Spacebar) düyməsi ilə yuxarı uç.");
            Console.WriteLine("Borulardan və yerdən yayın.");
            Console.WriteLine("\nBaşlamaq üçün Enter düyməsini sıxın...");
            Console.ReadKey(true);

            InitializeGame(); // Oyunu ilkin vəziyyətə gətir

            // Əsas Oyun Dövrü
            while (isRunning)
            {
                HandleInput();
                UpdateGame();
                CheckCollision();
                DrawGame();
                Thread.Sleep(GameSpeed);
            }

            // Oyun bitdikdə
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n****************************");
            Console.WriteLine("*** OYUN BITDI! ***");
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Final Nəticəniz: {score}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nYenidən oynamaq üçün 'r', çıxmaq üçün başqa bir düyməni sıxın...");

            ConsoleKeyInfo choice = Console.ReadKey(true);
            if (choice.Key == ConsoleKey.R)
            {
                Start(); // Oyunu yenidən başlat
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