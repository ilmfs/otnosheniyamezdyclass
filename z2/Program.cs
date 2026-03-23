using System;

namespace z2
{
    class Developer
    {
        public string Name { get; }
        public Developer(string name)
        {
            Name = name;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"разработчик: {Name}");
        }
    }
    class Player
    {
        public string Nickname { get; }
        public Player(string nickname)
        {
            Nickname = nickname;
        }
    }
    class GameWorld
    {
        public string WorldName { get; }
        public GameWorld(string name)
        {
            WorldName = name;
        }

        public void Load()
        {
            Console.WriteLine($"мир '{WorldName}' загружается...");
        }
    }
    class VideoGame
    {
        public string Title { get; }
        public Developer Developer { get; }    
        public Player[] Players { get; set; }   
        private GameWorld world;                
        public VideoGame(string title, Developer developer, string worldName)
        {
            Title = title;
            Developer = developer;
            world = new GameWorld(worldName);   
        }
        public void StartGame()
        {
            Console.WriteLine($"\nзапуск игры: {Title}");
            Developer.ShowInfo();
            world.Load();
            Console.WriteLine("игроки в игре:");
            foreach (var p in Players)
                Console.WriteLine($" - {p.Nickname}");
            Console.WriteLine("игра успешно запущена!");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Developer dev1 = new Developer("PixelForge");
            Developer dev2 = new Developer("DreamSoft");
            Player[] playersA = { new Player("Fox"), new Player("Luna") };
            Player[] playersB = { new Player("Rex"), new Player("Nova"), new Player("Zero") };
            VideoGame[] games =
            {
                new VideoGame("Forest Quest", dev1, "Enchanted Woods") { Players = playersA },
                new VideoGame("Star Arena", dev2, "Galaxy-9") { Players = playersB }
            };
            foreach (var game in games)
                game.StartGame();
            Console.ReadLine();
        }
    }
}
