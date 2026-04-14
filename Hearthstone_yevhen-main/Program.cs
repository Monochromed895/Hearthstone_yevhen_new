using System;
using System.Text;
using System.Text.Json;

namespace Hearthstone
{
    public class Program
    {
        private static readonly Dictionary<int, string> MainMenu = new()
        {
            [0] = "Exit",
            [1] = "Register",
            [2] = "Login"
        };
        
        // main асинхроний
        public static async Task Main(string[] args)
        {
            Console.Title = "Hearthstone";
            
            SetSettings(150, 50);
            
            string path = Path.Combine(AppContext.BaseDirectory, "Data");
            Console.WriteLine($"Path: {path}");
            
            string jsonPath = Directory.GetFiles(path).FirstOrDefault(x => x.EndsWith(".json"));
            List<Card> allCards = await GetCardsFromJsonAsync(jsonPath);
            
            while (true)
            {
                int choice = ShowMenu("Main Menu", MainMenu);
                PlayerProfile? user = null;

                switch (choice)
                {
                    case 0:
                        return;
                    case 1:
                        user = await AuthService.RegisterAsync();
                        break;
                    case 2:
                        user = await AuthService.LoginAsync();
                        break;
                }

                if (user != null)
                {
                    await PlayerMenuAsync(user, allCards);
                }
            }
        }

        private static async Task PlayerMenuAsync(PlayerProfile user, List<Card> allCards)
        {
            // Додано меню
            Console.WriteLine($"1 - {user.Username} vs Bot");
            Console.WriteLine($"2 - {user.Username} vs Player2");

            int mode = int.Parse(Console.ReadLine());

            Character player1 = new Character(user.Username, 3, allCards);
            Character player2;
            // тут не треба передавати новий список, він вже у тебе і так створений

            if (mode == 1)
            {
                player2 = new Character("Bot", 3, allCards);
            }
            else
            {
                player2 = new Character("Player 2", 3, allCards);
                // тут можна додати реестрацію, або логінізацію другого User
            }
            
            for (int i = 0; i < 3; i++)
            {
                player1.ChooseCard();
                player2.ChooseCard();
                await Task.Delay(1000);
            }

            Console.Clear();

            while (true)
            {
                Console.Clear();
                
                Console.WriteLine($"{user.Username} - userWins {user.Wins} - userLoose {user.Losses} -  vs Bot");
                
                Console.WriteLine("Player Choose Card");
                player1.ChooseCard();

                Console.WriteLine("Show all Player's Cards: ");
                player1.DisplayCardsOnHand();

                Card playerCard = null;

                while (playerCard == null)
                {
                    Console.Write("Player Choose Cards: ");
                    int selectedIndex = int.Parse(Console.ReadLine());
                    playerCard = player1.GetCardFromIndex(selectedIndex);
                }

                /*Console.WriteLine($"{player.Name} Choose Card: {playerCard.Name}");
                playerCard.Draw();*/

                Console.WriteLine("Enter any key for continue");
                Console.ReadKey();

                Console.Clear();

                Console.WriteLine($"{player2.Name} start play");
                player2.ChooseCard();

                Card enemyCard;

                if (mode == 1) // bot
                {
                    Random random = new Random();
                    int index = random.Next(0, player2.CardsOnHand.Count);
                    enemyCard = player2.GetCardFromIndex(index);
                }
                else
                {
                    Console.Write("Player 2 choose card: ");
                    int index = int.Parse(Console.ReadLine());
                    enemyCard = player2.GetCardFromIndex(index);
                }


                Console.WriteLine($"{player2.Name} play card {enemyCard.Name}");

                await Task.Delay(3000);

                Console.Clear();

                Console.WriteLine($"{player1.Name} attack card: {playerCard.Name}");
                Console.ForegroundColor = ConsoleColor.Green;
                playerCard.Draw();

                Console.ResetColor();

                Console.WriteLine($"{player2.Name} attack card: {enemyCard.Name}");
                Console.ForegroundColor = ConsoleColor.Red;
                enemyCard.Draw();

                playerCard.HealthComponent.TakeDamage(enemyCard.AttackPower);
                enemyCard.HealthComponent.TakeDamage(playerCard.AttackPower);

                if (!enemyCard.HealthComponent.IsAlive && playerCard.HealthComponent.IsAlive)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{player1.Name} is win");
                    Console.ResetColor();
                    player2.HealthComponent.TakeDamage(1);
                }
                else if (!playerCard.HealthComponent.IsAlive && enemyCard.HealthComponent.IsAlive)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{player1.Name} is lose");
                    Console.ResetColor();
                    player1.HealthComponent.TakeDamage(1);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"draw!");
                    Console.ResetColor();
                }

                await Task.Delay(2000);

                player2.RemoveCardFromHand(enemyCard);
                player1.RemoveCardFromHand(playerCard);

                Console.WriteLine(
                    $"PlayerHealth {player1.HealthComponent.Health}  - EnemyHealth {player2.HealthComponent.Health}");
                Console.WriteLine(
                    $"Player {player1.HealthComponent.IsAlive} - Enemy {player2.HealthComponent.IsAlive}");

                if (!player1.HealthComponent.IsAlive)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{player1.Name} is dead");
                    Console.WriteLine($"{player2.Name} won!");
                    Console.WriteLine("Enter any key for exit...");
                    // додано
                    user.Wins++;
                    AuthService.SaveAsync(new List<PlayerProfile>(){user});
                    //
                    Console.ReadKey();
                    break;
                }
                else if (!player2.HealthComponent.IsAlive)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{player2.Name} is dead");
                    Console.WriteLine($"{player1.Name} won!");
                    Console.WriteLine("Enter any key for exit...");

                    // додано
                    user.Losses++;
                    AuthService.SaveAsync(new List<PlayerProfile>(){user});
                    //
                    Console.ReadKey();
                    break;
                }
                else if (player1.CardsOnHand.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"It's a draw!");
                    Console.WriteLine("Enter any key for exit...");
                    Console.ReadKey();
                    break;
                }

                Console.ReadKey();
            }
        }

        private static int ShowMenu(string title, Dictionary<int, string> menu)
        {
            int selected = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"==== {title} ====\n");
                Console.ResetColor();

                int index = 0;
                foreach (var item in menu)
                {
                    if (index == selected)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }

                    Console.WriteLine($" {item.Value}");
                    Console.ResetColor();
                    index++;
                }

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                    selected = (selected - 1 + menu.Count) % menu.Count;

                if (key == ConsoleKey.DownArrow)
                    selected = (selected + 1) % menu.Count;

            } while (key != ConsoleKey.Enter);

            return menu.ElementAt(selected).Key;
        }

        private static void SetSettings(int width, int height)
        {
            Console.CursorVisible = false;
            if (OperatingSystem.IsWindows())
            {
                Console.WindowWidth = width;
                Console.WindowHeight = height;
            }
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
        }

        private static async Task<List<Card>> GetCardsFromJsonAsync(string jsonPath)
        {
            List<Card> allcards = new List<Card>();

            try
            {
                string json = await File.ReadAllTextAsync(jsonPath);
                allcards = JsonSerializer.Deserialize<List<Card>>(json) ?? new List<Card>() ;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            
            return allcards;
        }
    }
}
