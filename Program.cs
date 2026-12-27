/*
    kodotsorsol() kesz 
    tippetker() kesz 
    kiertekel() kesz 
    tablababerak() kesz 
    tablatrajzol() kesz 
    jatek() kesz 
    fomenu() kesz 
    dicsosegtabla() 
    account() kesz?
    fomenuKiir() kesz
    fomenuhasznalat() kesz
    json tutorial: https://www.youtube.com/watch?v=Ltp-cE3134s
*/

using System.ComponentModel;
using System.Net.Http.Headers;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Linq;
using System.IO;
using System.Text.Json;
using System.Runtime.InteropServices;

List<char> rejtettKod = new List<char>();
List<char> felfedettKod = new List<char>();
List<char> tippeltKod = new List<char>();
char pUserI = ' ';
bool gyozelem;

int nehez = 10;
int korokNehez = 15;

int kozepes = 5;
int korokKozepes = 15;

int konnyu = 3;
int korokKonnyu = 15;

int winCounter = 0;
int failcounter = 0;
string felhasznaloNev = "";




/* json */
List<Player> leaderboard =
[
    new Player ("balinT", 100, 0),
    new Player("Gyuri", 69, 420),
    new Player ("Krisz", 40, 12),
    new Player ("Domi", 74, 0),
    new Player ("Trisztan", 67, 67),
];
var options = new JsonSerializerOptions
{
    WriteIndented = true
};


void account()
{
    bool newUser = false;
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("+----------------------------------------------------------------------+");
    Console.Write("| Kérlek add meg a felhasználóneved (ne használj ékezetet!) ");
    felhasznaloNev = Console.ReadLine();
    Console.WriteLine("+----------------------------------------------------------------------+");

    //firsordefault, ha van egyezés igaz értékkel tér vissza, ha nem, nullával
    Player existingPlayer = leaderboard.FirstOrDefault(p => p.Username == felhasznaloNev);

    if (existingPlayer != null)
    {
        Console.WriteLine("+-----------------------+");
        Console.WriteLine($"| Üdv Újra {existingPlayer.Username}       |\n| Győzelmeid száma: {existingPlayer.wins} |\n| vereségeid száma: {existingPlayer.looses}   |");
        Console.WriteLine("+-----------------------+");
        winCounter = existingPlayer.wins;
        failcounter = existingPlayer.looses;
    }
    else
    {
        var newPlayer = new Player(felhasznaloNev, 0, 0);
        leaderboard.Add(newPlayer);
        newUser = true;
        string json = JsonSerializer.Serialize(leaderboard, options);
        File.WriteAllText("scoreboard.json", json);
    }
    if (newUser == true)
    {
        Console.WriteLine("+-----------------------+");
        Console.WriteLine($"| Új fiók létrehozva:   |\n| Felhasználónév: {felhasznaloNev}   |\n| Győzelmeid száma: {winCounter}   |\n| Vereségeid száma: {failcounter}   |");
        Console.WriteLine("+-----------------------+");
    }
}     
    

void eredmenytabla()
{
    foreach (Player p in leaderboard)
    {
        string json = JsonSerializer.Serialize(p, options);
        Console.WriteLine($"Felhasználónév: {p.Username}        Győzelmek: {p.wins}        Vereségek: {p.looses}");
    }
}

void scoreboardUpdate()
{
    bool found = false;

    for (int i = 0; i < leaderboard.Count; i++)
    {
        if (leaderboard[i].Username == felhasznaloNev)
        {
            leaderboard[i].wins = winCounter;
            leaderboard[i].looses = failcounter;

            found = true;
            break;
        }
    }
    string jsonOutput = JsonSerializer.Serialize(leaderboard, options);
    File.WriteAllText("scoreboard.json", jsonOutput);
}

void controls()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|        Controls        |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|   nyomd meg a gombot:  |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|        p - piros       |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|        k - kék         |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|        z - zöld        |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|      r - rózsaszín     |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|        l - lila        |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|       b - fekete       |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|        w - fehér       |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|        s - sárga       |");
    Console.WriteLine("+------------------------+");
    Console.ResetColor();
}


void fomenuKiir()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|    1.  Könnyű Játék    |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|    2.  Közepes Játék   |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|    3.  Nehéz Játék     |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|    4.  ScoreBoard      |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|    5.  Controls        |");
    Console.WriteLine("+------------------------+");
    Console.WriteLine("|   ESC  Kilépés         |");
    Console.WriteLine("+------------------------+");
    Console.ResetColor();
}


void fomenuhasznalat()
{
    Thread.Sleep(4000);
    Console.Clear();
    do
    {
        fomenuKiir();
        Console.WriteLine("Válassz menüpontot: ");
        char input = Console.ReadKey(true).KeyChar;

        switch (input)
        {
            case '1':
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                jatek(korokKonnyu, konnyu);
                Thread.Sleep(2500);
                Console.Clear();
                break;

            case '2':
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                jatek(korokKozepes, kozepes);
                Thread.Sleep(2500);
                Console.Clear();
                break;

            case '3':
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Magenta;
                jatek(korokNehez, nehez);
                Thread.Sleep(2500);
                Console.Clear();
                break;

            case '4':
                Console.Clear();
                eredmenytabla();
                backFomenu();
                break;

            case '5':
                controls();
                backFomenu();
                Console.Clear();
                break;

            /* a \x1b az escape-et jelöli, a .KeyChar miatt kell használni, mert nem az nem a lenyomott betű információját, hanem karakterét figyeli */
            case '\x1b':
                Environment.Exit(1);


                break;

            default:
                Console.WriteLine("érvénytelen menüpont: ");
                Thread.Sleep(1500);
                Console.Clear();
                break;
        }

    } while (true);
}

void backFomenu()
{
    Console.WriteLine("Vissza a főmenübe: esc");
    char useri = Console.ReadKey(true).KeyChar;
    if (useri == '\x1b')
        fomenuhasznalat();
}

char jatekSorsol()
{
    int genSzam = Random.Shared.Next(1, 9);
    if (genSzam == 1)
    {
        return 'p';
    }
    else if (genSzam == 2)
    {
        return 'k';
    }
    else if (genSzam == 3)
    {
        return 'z';
    }
    else if (genSzam == 4)
    {
        return 's';
    }
    else if (genSzam == 5)
    {
        return 'l';
    }
    else if (genSzam == 6)
    {
        return 'r';
    }
    else if (genSzam == 7)
    {
        return 'w';
    }
    else
    {
        return 'b';
    }
}

void tablatFeltolt(int hany)
{
    for (int i = 0; i < hany; i++)
    {
        rejtettKod.Add(jatekSorsol());
        tippeltKod.Add(' ');
    }
}

void keszTablatRajzol()
{
    for (int i = 0; i < rejtettKod.Count; i++)
    {
        if (rejtettKod[i] == 'p')
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"{rejtettKod[i]} ");
            Console.ResetColor();
        }

        else if (rejtettKod[i] == 'k')
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"{rejtettKod[i]} ");
            Console.ResetColor();
        }

        else if (rejtettKod[i] == 'z')
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"{rejtettKod[i]} ");
            Console.ResetColor();
        }

        else if (rejtettKod[i] == 's')
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{rejtettKod[i]} ");
            Console.ResetColor();
        }

        else if (rejtettKod[i] == 'l')
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write($"{rejtettKod[i]} ");
            Console.ResetColor();
        }

        else if (rejtettKod[i] == 'r')
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write($"{rejtettKod[i]} ");
            Console.ResetColor();
        }

        else if (rejtettKod[i] == 'w')
        {
            Console.Write($"{rejtettKod[i]} ");
        }

        else if (rejtettKod[i] == 'b')
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Write($"{rejtettKod[i]} ");
            Console.ResetColor();
        }
    }
}

List<char> TippetKer() {
        for (int i = 0; i < tippeltKod.Count; i++)
        {
            bool run = true;
            do 
            {
                Console.Write("Adj egy színt, ami benne lehet: ");
                bool bemenet = char.TryParse(Console.ReadLine(), out pUserI);
                if (bemenet == true)
                {
                    if (pUserI == 'p' || pUserI == 'k' || pUserI == 'z' || pUserI == 'r' || pUserI == 'b' || pUserI == 'w' || pUserI == 'r' || pUserI == 'l' || pUserI == 's')
                    {
                        tippeltKod[i] = pUserI;
                        run = false;
                    }
                    else 
                    {
                        Console.WriteLine("Nem megfelelő bemenet");
                        continue;
                    }
                }
                else 
                {
                    Console.WriteLine("Nem megfelelő bemenet");
                    continue;
                }    
            } while (run);
        
        }
    return felfedettKod;
}

void kiertekel()
{
    /*
    for (int i = 0; i < rejtettKod.Count; i++)
    {
        if (rejtettKod[i] == tippeltKod[i])
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("*");
            Console.ResetColor();
        }
        else if (rejtettKod[i] != tippeltKod[i] && rejtettKod.Contains(tippeltKod[i]))
        {
            if (rejtettKod[0] != tippeltKod[i] && rejtettKod[rejtettMax-1] != tippeltKod[i] && rejtettKod[1] != tippeltKod[i])
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("*");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("*");
                Console.ResetColor();
            }
        }
        else
        {
            Console.ForegroundColor= ConsoleColor.Red;
            Console.Write("*");
            Console.ResetColor();
        }

    }
    Console.WriteLine();
    */

    // ai segítséggel - 
    int n = rejtettKod.Count;
    ConsoleColor[] eredmeny = new ConsoleColor[n];
    bool[] rejtettFelhasznalva = new bool[n];
    bool[] tippeltFelhasznalva = new bool[n];

    for (int i = 0; i < n; i++)
    {
        if (rejtettKod[i] == tippeltKod[i])
        {
            tippeltFelhasznalva[i] = true;
            rejtettFelhasznalva[i] = true;
            eredmeny[i] = ConsoleColor.Green;
        }
    }

    for (int i = 0; i < n; i++)
    {
        if (tippeltFelhasznalva[i])
            continue;

        int talalatIndex = -1;
        for (int j = 0; j < n; j++)
        {
            if (!rejtettFelhasznalva[j] && rejtettKod[j] == tippeltKod[i])
            {
                talalatIndex = j;
                break;
            }
        }

        if (talalatIndex != -1)
        {
            eredmeny[i] = ConsoleColor.Yellow;
            rejtettFelhasznalva[talalatIndex] = true;
        }
        else
        {
            eredmeny[i] = ConsoleColor.Red;
        }

    }

    foreach (ConsoleColor szin in eredmeny)
    {
        Console.ForegroundColor = szin;
        Console.Write('*');
        Console.ResetColor();
    }
    Console.WriteLine();

}

bool jatek(int korok, int nehezseg)
{
    tablatFeltolt(nehezseg);
    for (int i = 0; i < korok; i++)
    {
        TippetKer();
        kiertekel();
        /* a system.linq beimportolása után működik, megnézi, hogy a két lista mind indexben, mind elemeiben megegyezik */
        if (rejtettKod.SequenceEqual(tippeltKod))
        {
            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine("+------------------------------------------+");
            Console.WriteLine("| A játéknak vége, minden színt kitaláltál |");
            Console.WriteLine($"| Frissített győzelmeid száma {winCounter} |");
            Console.WriteLine("+------------------------------------------+");
            gyozelem = true;
            winCounter++;
            scoreboardUpdate();
            return gyozelem;
        }
    }
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("+--------------------------------------------+");
    Console.WriteLine("|     A körök elfogytak, a játéknak vége     |");
    Console.WriteLine($"| Frissített verességeid száma {failcounter} |");
    Console.WriteLine("+--------------------------------------------+");
    keszTablatRajzol();
    failcounter++;
    scoreboardUpdate();
    gyozelem = false;
    return gyozelem;
}


account();
fomenuhasznalat();

/* json  */
class Player
{
    public string Username { get; set; }
    public int wins { get; set; }
    public int looses { get; set; }

    public Player(string username, int wins, int looses)
    {
        Username = username;
        this.wins = wins;
        this.looses = looses;
    }
}


/*
// Optional: in classic Mastermind, feedback pegs are unsorted so they don't leak positions.
// Remove the next line if you intentionally want per-slot colors.
Array.Sort(eredmeny, (a, b) => ColorOrder(a).CompareTo(ColorOrder(b)));

for (int i = 0; i < n; i++)
{
    Console.ForegroundColor = eredmeny[i];
    Console.Write("*");
    Console.ResetColor();
}
Console.WriteLine();


static int ColorOrder(ConsoleColor color) => color switch
{
    ConsoleColor.Green => 0,
    ConsoleColor.Yellow => 1,
    _ => 2
};
*/