using System;
using System.Collections.Generic;
using System.Linq;

class Player
{
    public string Name;

    public Player(string name)
    {
        Name = name;
    }
}

class Team
{
    public string Name;
    public List<Player> Players = new List<Player>();
    public int Score;
    public int LastResult;

    public Team(string name)
    {
        Name = name;
        for (int i = 1; i <= 15; i++)
        {
            Players.Add(new Player(name + " игрок " + i));
        }
    }
}

abstract class Game
{
    protected static Random rnd = new Random();
    public string Name;

    public Game(string name)
    {
        Name = name;
    }

    protected abstract int PlayerResult();

    public void Play(List<Team> teams)
    {
        Console.WriteLine("=== Игра: " + Name + " ===");

        foreach (Team t in teams)
        {
            t.LastResult = 0;
            foreach (Player p in t.Players)
            {
                t.LastResult += PlayerResult();
            }
        }

        List<Team> sorted = teams.OrderByDescending(t => t.LastResult).ToList();
        int[] points = { 4, 3, 2, 1 };

        for (int i = 0; i < sorted.Count; i++)
        {
            sorted[i].Score += points[i];
            Console.WriteLine((i + 1) + " место: " + sorted[i].Name +
                " (результат " + sorted[i].LastResult + ", очков получено " + points[i] + ")");
        }
        Console.WriteLine();
    }
}

class Beach : Game
{
    public Beach() : base("Пляж") { }

    protected override int PlayerResult()
    {
        return rnd.Next(0, 11);
    }
}

class Mousetrap : Game
{
    public Mousetrap() : base("Мышеловка") { }

    protected override int PlayerResult()
    {
        return rnd.Next(0, 8);
    }
}

class Sea : Game
{
    public Sea() : base("Море") { }

    protected override int PlayerResult()
    {
        return rnd.Next(1, 12);
    }
}

class Fishing : Game
{
    public Fishing() : base("Рыбалка") { }

    protected override int PlayerResult()
    {
        return rnd.Next(0, 9);
    }
}

class Postmen : Game
{
    public Postmen() : base("Почтальоны") { }

    protected override int PlayerResult()
    {
        return rnd.Next(2, 10);
    }
}

class Slide : Game
{
    public Slide() : base("Горка") { }

    protected override int PlayerResult()
    {
        return rnd.Next(0, 13);
    }
}

class TugOfWar : Game
{
    public TugOfWar() : base("Перетягивание каната") { }

    protected override int PlayerResult()
    {
        return rnd.Next(1, 15);
    }
}

class BigRaces
{
    private List<Team> teams = new List<Team>();
    private List<Game> games = new List<Game>();

    public void AddTeam(Team team)
    {
        teams.Add(team);
    }

    public void AddGame(Game game)
    {
        games.Add(game);
    }

    public void Start()
    {
        Console.WriteLine("Шоу «Большие гонки» начинается!");
        Console.WriteLine();

        foreach (Game g in games)
        {
            g.Play(teams);
        }

        Console.WriteLine("=== Итоги ===");
        List<Team> result = teams.OrderByDescending(t => t.Score).ToList();
        for (int i = 0; i < result.Count; i++)
        {
            Console.WriteLine((i + 1) + " место: " + result[i].Name + " - " + result[i].Score + " очков");
        }
        Console.WriteLine();
        Console.WriteLine("Победитель: " + result[0].Name);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        BigRaces show = new BigRaces();

        show.AddTeam(new Team("Россия"));
        show.AddTeam(new Team("Франция"));
        show.AddTeam(new Team("Китай"));
        show.AddTeam(new Team("Казахстан"));

        show.AddGame(new Beach());
        show.AddGame(new Mousetrap());
        show.AddGame(new Sea());
        show.AddGame(new Fishing());
        show.AddGame(new Postmen());
        show.AddGame(new Slide());
        show.AddGame(new TugOfWar());

        show.Start();
    }
}