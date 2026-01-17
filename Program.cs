namespace COMP003A.Assignment1;

class Program
{
    /* Facts 1-10 */
    private static string[] _topFacts =
    {
        "My favorite color is blue.",
        "I play guitar and bass guitar.",
        "I write with my left hand, but am right-handed for most other things.",
        "My favorite foods include enchiladas, ceviche (de pescado) and takoyaki.",
        "My favorite school subject is mathematics.",
        "I have been programming for over 10 years.",
        "My current favorite anime is CITY: the Animation.",
        "I own several retro video game consoles, including the Nintendo 64.",
        "My favorite video game is Kirby Super Star.",
        "My favorite snack is dorayaki.",
    };

    /* Facts 11-20 */
    private static string[] _heightThings =
    {
        /* taller, shorter */
        "my sister", "my father",
        "Jack Black", "LeBron James",
        "a cat", "General Sherman, the largest tree in the world",
        "my ant", "my house",
        "a single bacterium", "the Sun, if it had proportionally sized legs",
    };

    /* Facts 21-30 */
    private static string[] _myThings =
    {
        "an NES",
        "a Super NES",
        "a Wii",
        "a Nintendo Switch",
        "a DSi",
        "a 3DS, though it no longer works",
        "more than one CRT television",
        "a tape deck",
        "a typewriter",
        "an assortment of various physical media without the hardware to read most of it",
    };

    /* Facts 31-40 */
    private static string[] _games =
    {
        "Super Mario World",
        "Minecraft",
        "Roblox",
        "Terraria (but only a little bit)",
        "Factorio",
        "Fortnite",
        "The Legend of Zelda (NES)",
        "Monopoly",
        "Tennis",
        "UNO on DirecTV",
    };
    private static bool[] _gamesStatus =
    {
        true, true, false, true, false,
        false, true, true, true, true,
    };
    
    /* Facts 41-50 */
    private static string[] _movies =
    {
        "Back to the Future",
        "Die Hard",
        "The Matrix",
        "Everything Everywhere All at Once",
        "SpongeBob",
        "Phineas and Ferb",
        "DanDaDan",
        "CITY: the Animation",
        "Girls' Last Tour",
        "The Hunger Games",
    };
    
    /* Facts 51-60 */
    private static string[] _foods =
    {
        "ceviche",
        "sushi",
        "takoyaki",
        "poutine",
        "anpan",
        "dorayaki",
        "daifukumochi",
        "katsudon",
        "udon",
        "cannoli",
    };
    
    /* Facts 61-70 */
    private static string[] _books =
    {
        "The Hunger Games",
        "Perfume: The Story of a Murderer",
        "Bocchi the Rock",
        "Azumanga Daioh",
        "Nichijou",
        "1984",
        "Fahrenheit 451",
        "Invisible Man",
        "Maus",
        "Bocchi the Rock Comic Anthology",
    };
    
    /* Facts 71-80 */
    private static string[] _inventions =
    {
        "a TV remote hardware emulator",
        "a custom video game device",
        "a Famicom Keyboard to USB adapter",
        "an NES/SNES controller to USB adapter",
        "a N64 controller to USB adapter",
        "a USB to N64 controller adapter",
        "a Transfer Pak hardware emulator",
        "a USB mouse to N64 mouse adapter",
        "a USB mouse to SNES mouse adapter",
        "a completely programmable universal remote",
    };
    
    /* Facts 81-90 */
    private static string[] _skills =
    {
        "bake cookies",
        "make scrambled eggs",
        "make an omelette",
        "solder",
        "design PCBs",
        "write a basic kernel",
        "sometimes win at Monopoly",
        "solder at a microscopic level",
        "train your dragon",
        "discover something which does not exist",
    };
    
    static void Main()
    {
        var facts = new string[100];

        /* Facts 1-10 */
        _topFacts.CopyTo(facts);
        
        /* Facts 11-20 */
        for (int i = 0; i < _heightThings.Length; i++)
        {
            /* Alternate between taller and shorter */
            facts[10+i] = $"I am {((i&1) == 0 ? "taller than" : "not quite as tall as")} {_heightThings[i]}.";
        }
        
        /* Facts 21-30 */
        for (int i = 0; i < _myThings.Length; i++)
        {
            facts[20+i] = $"I own {_myThings[i]}.";
        }
        
        /* Facts 31-40 */
        for (int i = 0; i < _heightThings.Length; i++)
        {
            facts[30+i] = $"I {(_gamesStatus[i] ? "have" : "have not")} played {_games[i]}.";
        }
        
        /* Facts 41-50 */
        for (int i = 0; i < _movies.Length; i++)
        {
            facts[40+i] = $"I {(i < 9 ? "have" : "have not")} watched {_movies[i]}.";
        }
        
        /* Facts 51-60 */
        for (int i = 0; i < _foods.Length; i++)
        {
            facts[50+i] = $"I {(i != 3 ? "have" : "have not")} tried {_foods[i]}.";
        }
        
        /* Facts 61-70 */
        for (int i = 0; i < _books.Length; i++)
        {
            facts[60+i] = $"I have {(i < 7 ? "read" : "yet to read")} {_books[i]}.";
        }
        
        /* Facts 71-80 */
        for (int i = 0; i < _inventions.Length; i++)
        {
            facts[70+i] = $"I have {(i < 8 ? "made" : "yet to make")} {_inventions[i]}.";
        }
        
        /* Facts 81-90 */
        for (int i = 0; i < _skills.Length; i++)
        {
            facts[80+i] = $"I {(i < 7 ? "can" : "cannot")} {_skills[i]}.";
        }
        
        /* Print facts */
        Console.WriteLine($"{facts.Length} Things About Me");
        for (int i = 0; i < facts.Length; i++)
        {
            Console.WriteLine($"{1+i}. {facts[i]}");
        }
    }
}