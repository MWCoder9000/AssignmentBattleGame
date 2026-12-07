using AssignmentBattleGame;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AssignmentBattleGame
{
    public class GameManager
    {
        //GameManager Singleton so only 1 instance
        private static GameManager instance;
        private GameManager() { }
        public static GameManager GetInstance()
        {
            if (instance == null)
                instance = new GameManager();
            return instance;
        }

        /// <summary>
        /// Information State
        /// </summary>
        int MemberUsed = 0; //Number of member in use
        SortPartyPair<IRoles, int, int, int, int>[] Party; //Array to hold the party members and their information for viewing descriptions and actual party.

        public int Randomiser(int Low, int High)
        {
            Random rand = new Random();
            return rand.Next(Low, High + 1); // Random number between Low and High (inclusive)
        }

        public void ViewDescription()
        {
            var Test = MakePartyPair(true);
            if (Test == null)
            {
                Console.WriteLine("You have chosen to return to the main menu.");
                return;
            }
            SortPartyPair<IRoles, int, int, int, int>[] Party = Test;
            Orderby(true);
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ReadKey();
            Console.Clear();
        }

        //Fill a party with 4 members and their information, or all 6 members if Viewing descriptions

        public SortPartyPair<IRoles, int, int, int, int>[] MakePartyPair(bool ALL)
        {
            int Total = 4; //Number of party members to create, default is 4 but if ALL is true then it will be 6
            if (ALL)
            {
                Total = 6;
                Console.WriteLine("You have chosen to view all roles and their descriptions.");
            }
            else
            {
                Console.WriteLine("You have chosen to make a party.");
            }
            Party = new SortPartyPair<IRoles, int, int, int, int>[Total];
            int _ = 0; //_  - increment variable to add to the Party array
            bool[] OptionsTaken = new bool[6]; // Array to track which options have been taken
            while (_ <= Total - 1)
            {
                HumanFactory humanFactory = new HumanFactory();
                string role = "RoleHolder";
                string name = "Placeholder";
                int Choice = -1;
                if (!ALL)
                {
                    Choice = GetOption(OptionsTaken);
                    if (Choice == -1) //returns 0 - 1 = -1
                    {
                        return null; // If the user chooses to exit, return null to indicate that the party creation was canceled
                    }
                }
                else
                {
                    Choice = _; // If viewing all roles, just use the index as the choice
                }

                OptionsTaken[Choice] = true; // Mark the chosen option as taken
                switch (Choice)
                {
                    case 0:
                        role = "Hunter";
                        break;
                    case 1:
                        role = "Priest";
                        break;
                    case 2:
                        role = "Warlock";
                        break;
                    case 3:
                        role = "Paladin";
                        break;
                    case 4:
                        role = "Rogue";
                        break;
                    case 5:
                        role = "Monk";
                        break;
                }
                if (!ALL)
                {
                    Console.WriteLine($"Enter a name for your character of role: {role}");
                    name = Console.ReadLine();
                }
                else
                {
                    name = role; // If viewing all roles, just use the role name as the character name
                }
                IRoles partyMember = humanFactory.CreateRole(role, name, _);
                Party[_] = new SortPartyPair<IRoles, int, int, int, int>(partyMember, partyMember.ReturnID(), partyMember.ReturnHP(), partyMember.ReturnAttack(), partyMember.ReturnDefense());
                _++; // Increment the index for the next character
            }
            return Party;
        }

        //if filling party choose 4 different roles to take into battle.
        public int GetOption(bool[] OptionsTaken)
        {
            while (true)
            {
                Console.WriteLine("Choose a role to add it to your party:\n0. Exit\n1. Hunter: A long-range marksman ready to snipe down his foes\n2. Priest: A holy follower dedicated to healing and protection\n3. Warlock: A dark sorcerer who wields the power of shadows\n4. Paladin: A righteous knight who stands as a beacon of hope\n5. Rogue: A swift and cunning assassin who strikes from the shadows\n6. Monk: A disciplined fighter who masters the art of martial arts\n7. View Descriptions");
                bool ValidInput = int.TryParse(Console.ReadLine(), out int UserInput);
                if (UserInput == 7)
                {
                    ViewDescription();
                }
                
                if (!ValidInput || UserInput < 0 || UserInput > 7)
                {
                    Console.WriteLine("Invalid input. Please enter a number between 0 and 7.");
                    Thread.Sleep(1000);
                    Console.Clear();
                }
                else if (UserInput == 0)
                {
                    Console.WriteLine("You have chosen to return to main menu.");
                    Thread.Sleep(1000);
                    Console.Clear();
                }
                else if (OptionsTaken[UserInput - 1])
                {
                    Console.WriteLine("This option has already been taken. Please choose another option.");
                    Thread.Sleep(1000);
                    Console.Clear();
                }
                else
                {
                    Console.Clear();
                    return UserInput - 1;
                }
            }
        }

        //Choose how to order the party members by their stats, and then display the ordered list from highest to lowest
        public void Orderby(bool infinite)
        {
            while (true)
            {
                int OrderBySetting = WhatToOrderBy();
                if (OrderBySetting == 0)
                {
                    return;
                }
                Console.Clear();
                if (OrderBySetting == 1)
                {
                    Console.WriteLine("You have chosen to order the roles by ID.");
                }
                else if (OrderBySetting == 2)
                {
                    Console.WriteLine("You have chosen to order the roles by HP.");
                }
                else if (OrderBySetting == 3)
                {
                    Console.WriteLine("You have chosen to order the roles by Attack.");
                }
                else
                {
                    Console.WriteLine("You have chosen to order the roles by Defense.");
                }
                ReOrderParty(OrderBySetting);
                for (int i = 0; i < Party.Length; i++)
                {
                    Console.WriteLine($"Role: {Party[i].PartyMember.ReturnClass()}\nName: {Party[i].PartyMember.ReturnName()}\nID: {Party[i].ID}\nHP: {Party[i].PartyMember.ReturnHP()}\nAttack: {Party[i].Attack}\nDefense: {Party[i].Defense}");
                    Console.WriteLine("");

                }
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                if (!infinite)
                {
                    return;
                }
                Console.Clear();
            }
        }

        public void ReOrderParty(int OrderBySetting)
        {
            for (int write = 0; write < Party.Length; write++)
            {
                bool ReOrder = false;
                for (int sort = 0; sort < Party.Length - 1; sort++)
                {
                    switch (OrderBySetting)
                    {
                        case 1: // Order by ID
                            if (Party[sort].ID < Party[sort + 1].ID)
                            {
                                Swap(sort);
                                ReOrder = true;
                            }
                            break;
                        case 2: // Order by HP
                            if (Party[sort].PartyMember.ReturnHP() < Party[sort + 1].PartyMember.ReturnHP())
                            {
                                Swap(sort);
                                ReOrder = true;
                            }
                            break;
                        case 3: // Order by Attack
                            if (Party[sort].Attack < Party[sort + 1].Attack)
                            {
                                Swap(sort);
                                ReOrder = true;
                            }
                            break;
                        case 4: // Order by Defense
                            if (Party[sort].Defense < Party[sort + 1].Defense)
                            {
                                Swap(sort);
                                ReOrder = true;
                            }

                            break;
                        default:
                            Console.WriteLine("Invalid OrderBySetting. No reordering performed.");
                            break;
                    }
                }
                if (!ReOrder)
                {
                    break; // Exit the loop if no swaps were made, indicating the array is sorted
                }
            }
        }

        public void Swap(int sort)
        {
            SortPartyPair<IRoles, int, int, int, int> temp = Party[sort + 1];
            Party[sort + 1] = Party[sort];
            Party[sort] = temp;
        }

        public int WhatToOrderBy()
        {
            while (true)
            {
                Console.WriteLine("Opponent HP: " + Opponent.ReturnHP());
                int UserInput = 0;
                Console.WriteLine("Choose how to order the roles (Highest to Lowest):\n0. Exit\n1. By ID\n2. By HP\n3. By Attack\n4. By Defense");
                bool ValidInput = int.TryParse(Console.ReadLine(), out UserInput);
                if (!ValidInput || UserInput < 0 || UserInput > 4)
                {
                    Console.WriteLine("Invalid input. Please enter a number between 0 and 4.");
                }
                else
                {
                    return UserInput;
                }
            }
        }

        //Choose whether to fight a boss or not, and choose the difficulty level between 1-10
        public int SetDifficulty()
        {
            //Choose difficulty between 1-10
            int Difficulty = 0;
            while (true)
            {
                Console.WriteLine("Choose a difficulty level between 1 and 10:");
                bool ValidInput = int.TryParse(Console.ReadLine(), out Difficulty);
                if (!ValidInput || Difficulty < 1 || Difficulty > 10) //Invalid input check
                {
                    Console.WriteLine("Invalid difficulty level. Please choose a number between 1 and 10.");
                }
                else
                {
                    for (int i = 0; i < Party.Length; i++)
                    {
                        Party[i].PartyMember.LevelUp(Difficulty-1); //Diff - 1 as starts at lv 1
                    }
                    
                    return Difficulty;
                }
            }
        }
        public bool ChooseBoss()
        {
            while (true)
            {
                Console.WriteLine("Do you want to fight a boss? (Y/N)");
                string userInput = Console.ReadLine();
                if (userInput.ToUpper() == "Y")
                {
                    return true;
                }
                else if (userInput.ToUpper() == "N")
                {
                    return false;
                }
                Console.WriteLine("Invalid input. Please enter Y or N.");
            }
        }


        /// <summary>
        /// Play State
        /// </summary>

        int Diff = 0;
        bool IsBoss = false;
        int Turns = 0;
        ClassTXT FightTXT; //New instance of ClassTXT created when a new fight begins
        Enemy Opponent; //Enemy instance created when a new fight begins

        //Beginning of the game logic
        public void StartGame()
        {
            //Test if Continue Exists + return if used
            if (HaveContinue()) //Returned true if user wants to continue previous game
            {
                ContinueGame();
                return;
            }
            //Returned false cause user wants to start a new game
            NewGame();
        }
        //Tests if a continue exists and returns true or false whether used
        public bool HaveContinue()
        {
            bool Exists = false;
            if (FightTXT != null)
            {
                Console.WriteLine("You have previously played a game and have a saved game in memory.");
                Exists = true;
            }
            else if (JsonExists())
            {
                Console.WriteLine("You have a saved game in JSON format.");
                Exists = true;
            }
            if (Exists)
            {
                return UserOptionContinue();
            }
            return false;
        }
        public void TestJson()
        {
            if (FightTXT != null)
            {
                AddToJson();
                Console.WriteLine("Game state has been saved to JSON format.");
            }
            else
            {
                Console.WriteLine("No game state in memory to save to JSON.");
            }
        }
        public void AddToJson()
        {
            List<IRoles> party = new List<IRoles>();
            for (int _ = 0; _ < Party.Length; _++)
            {
                party.Add(Party[_].PartyMember); // Add the party members to the list
            }
            JsonClass JsonData = new JsonClass(party, Party.Length, Diff, IsBoss, Opponent, Turns, FightTXT); // Create a new instance of JsonClass with the current game state

            //Serialise Data
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(JsonData, options);
            File.WriteAllText("JsonData.json", json); // Save the JSON data to a file

        }
        public bool JsonExists()
        {
            try
            {
                StreamReader r = new StreamReader("JsonData.json");
                string jsonData = File.ReadAllText("JsonData.json");
                JsonClass JsonData = JsonSerializer.Deserialize<JsonClass>(jsonData);
                return true;
            }
            catch
            {
                return false; //No file exists
            }
        }
        public bool LoadFromJson()
        {
            try
            {
                string jsonData = File.ReadAllText("JsonData.json");
                JsonClass JsonData = JsonSerializer.Deserialize<JsonClass>(jsonData);
                Party = new SortPartyPair<IRoles, int, int, int, int>[JsonData.partycount];
                for (int _ = 0; _ < JsonData.partycount; _++)
                {
                    IRoles partyMember = JsonData.party[_];
                    Party[_] = new SortPartyPair<IRoles, int, int, int, int>(partyMember, partyMember.ReturnID(), partyMember.ReturnHP(), partyMember.ReturnAttack(), partyMember.ReturnDefense());
                }
                Diff = JsonData.Diff;
                IsBoss = JsonData.isBoss;
                Opponent = JsonData.Opponent;
                Turns = JsonData.Turns;
                FightTXT = JsonData.FightTXT;
                return true;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Non-existent file...");
                File.WriteAllText("JsonData.json", "[]"); //Reset File
            }
            catch (JsonException ex)
            {
                Console.WriteLine("Malformed JSON file: " + ex.Message);
                File.WriteAllText("JsonData.json", "[]"); //Reset File
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
            return false;
        }
        public bool UserOptionContinue()
        {
            while (true)
            {
                Console.WriteLine("You have a previous game saved.\nDo you want to continue your previous game? (Y/N)");
                string userInput = Console.ReadLine();
                if (userInput.ToUpper() == "Y")
                {
                    return true;
                }
                else if (userInput.ToUpper() == "N")
                {
                    return false;
                }
                Console.WriteLine("Invalid input. Please enter Y or N.");
            }
        }
        public void ContinueGame()
        {
            if (!LoadFromJson())
            {
                NewGame();
            }
            if (Rounds())
            {
                GameOver();
            }
            else
            {
                Console.WriteLine("You have chosen to return to the main menu.");
            }
        }

        public void NewGame()
        {
            FightTXT = new ClassTXT(); //New instance of ClassTXT created when a new fight begins
            //Choose 4 Characters and their roles
            Party = MakePartyPair(false);
            if (Party == null)
            {
                Console.WriteLine("Party creation was canceled.");
                return;
            }
            //Choose Level of difficulty
            Diff = SetDifficulty();
            //Choose if boss or not
            IsBoss = ChooseBoss();
            Thread.Sleep(1000);
            Console.Clear();
            Console.WriteLine("Starting Game...");
            CreateEnemy(IsBoss, Diff);
            //New game logic here
            if (Rounds())
            {
                GameOver();
            }
            else
            {
                Console.WriteLine("You have chosen to return to the main menu.");
            }
        }
        public void CreateEnemy(bool IsItBoss, int Difficulty)
        {
            if (IsItBoss)
            {
                Opponent = new Enemy(0, 500, Randomiser(0, 5), Difficulty, IsItBoss); //Create a boss enemy
            }
            else
            {
                Opponent = new Enemy(0, 500, Randomiser(0, 5), Difficulty); //Create a regular enemy
            }
        }
        public void GameOver()
        {
            Thread.Sleep(1000);
            Console.Clear();
            if (SaveGameTxT())
            {
                FightTXT.PrintTxT();
                Console.WriteLine("Creating a text file of your game log...");
                Thread.Sleep(1000);
            }
            else
            {
                Console.WriteLine("You have chosen not to create a text file of your game log.");
                Thread.Sleep(1000);
            }
        }

        public bool SaveGameTxT()
        {
            while (true)
            {
                Console.WriteLine("Do you want to create a text file of your game log? (Y/N)");
                string userInput = Console.ReadLine();
                if (userInput.ToUpper() == "Y")
                {
                    return true;
                }
                else if (userInput.ToUpper() == "N")
                {
                    return false;
                }
                Console.WriteLine("Invalid input. Please enter Y or N.");
            }
        }


        public bool Rounds()
        {
            int PlayerInflicted = 0;
            while (true)
            {
                Console.WriteLine($"Turn {Turns + 1}:");
                int PlayersChoice = PlayersTurn(0);
                if (PlayersChoice == 3)
                {
                    PlayerInflicted = Party[MemberUsed].PartyMember.SpecialMove(0);
                    if(PlayerInflicted == -100)
                    {
                        PlayersTurn(-1);
                        PlayerInflicted = 0;
                    }
                    else if(Party[MemberUsed].PartyMember.ReturnClass() == "Priest")
                    {
                        for (int i = 0; i < Party.Length; i++)
                        {
                            if (Party[i].PartyMember.NeedHealing())
                            {
                                Party[i].PartyMember.Heal(50);
                            }
                        }
                    }
                }
                if (PlayersChoice == 0)
                {
                    return false; // Player chose to save and return to menu
                }
                int ComputersChoice = ComputersTurn(PlayersChoice);
                int BattleResult = RespectChoices(PlayersChoice, ComputersChoice, PlayerInflicted);
                if (BattleResult == 11)
                {
                    Console.WriteLine("You have won the battle!");
                    return true;
                }
                if (BattleResult == 12)
                {
                    Console.WriteLine("You have lost the battle!");
                    return true;
                }
                Turns++;
            }
        }

        public int PlayersTurn(int value)
        {
            if (value == 0)
            {
                ChoosePartyMember();
            }
            return GetPlayerChoice(value);
        }

        public void ChoosePartyMember()
        {
            while (true)
            {
                Orderby(false);
                Console.Clear();
                Console.WriteLine("Choose a party member to take action:");
                for (int i = 0; i < Party.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {Party[i].PartyMember.ReturnName()} ({Party[i].PartyMember.ReturnClass()}, hp {Party[i].PartyMember.ReturnHP()})");
                }
                bool ValidInput = int.TryParse(Console.ReadLine(), out int MemberChoice);
                if (!ValidInput || MemberChoice < 1 || MemberChoice > Party.Length)
                {
                    Console.WriteLine($"Invalid input. Please enter a number between 1 and {Party.Length}.");
                    continue;
                }
                else if (!Party[MemberChoice - 1].PartyMember.IsAlive())
                {
                    Console.WriteLine($"{Party[MemberChoice - 1].PartyMember.ReturnName()} is defeated and cannot take action. Please choose another party member.");
                    continue;
                }
                else
                {
                    MemberUsed = MemberChoice - 1; // Store the index of the chosen party member
                    return;
                }
            }
        }

        public int NoSpecialMove()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Special move already used so removed that option for this turn");
                //Only Called when Special Move already used
                Console.WriteLine("Choose an action:\n1. Attack\n2. Defend\n3. View Party Status\n4. Save N Return to Menu\n\n\nEnemy Health: " + Opponent.ReturnHP());
                bool SPValidInput = int.TryParse(Console.ReadLine(), out int SPPlayerChoice);
                if (!SPValidInput || SPPlayerChoice < 1 || SPPlayerChoice > 4)
                {
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
                    continue;
                }
                else
                {
                    return SPPlayerChoice;
                }
            }
        }

        public int GetPlayerChoice(int value)
        {
            int PlayerChoice = 0;
            while (true)
            {
                if (value == -1)
                {
                    PlayerChoice = NoSpecialMove();

                    if (PlayerChoice > 2)
                        PlayerChoice++;
                }
                else
                {
                    Console.WriteLine("Choose an action:\n1. Attack\n2. Defend\n3. Special Move\n4. View Party Status\n5. Save N Return to Menu\n\n\nEnemy Health: " + Opponent.ReturnHP());
                    bool ValidInput = int.TryParse(Console.ReadLine(), out PlayerChoice);
                    if (!ValidInput || PlayerChoice < 1 || PlayerChoice > 5)
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                        continue;
                    }
                }
                switch (PlayerChoice)
                {
                    case 1:
                    case 2:
                    case 3:
                        return PlayerChoice; // Return the player's choice for attack, defend, or special move
                    case 4:
                        // View Party Status logic here
                        ViewDescription();
                        break;
                    case 5:
                        Console.WriteLine("You have chosen to save and return to the main menu.");
                        return 0;
                    default:
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                        break;
                }
                Console.Clear();
            }
        }

        //Randomises choice but for higher difficulty tries to react oppositely to the player's choice, but if the player defends then it will attack more often
        public int ComputersTurn(int PlayersChoice)
        {
            //Computer turn logic here
            //Enum for computer choice weighing Attack 70% to Defend 30% but defend increases for higher difficulty levels
            int Attack = 70 - (Diff); // Decrease attack weight as difficulty increases
            int Defend = 30 + (Diff); // Increase defend weight as difficulty increases
            int Total = Attack + Defend; //100% total weight
            int choice = Randomiser(1, 100); // Random number between 1 and 100
            if (Diff < 7)
            {

                if (choice <= Attack)
                {
                    return 1; // Attack
                }
                else
                {
                    return 2; // Defend
                }
            }
            else
            {
                if (PlayersChoice == 2) //Player Defend
                {
                    Attack = 75;
                    Defend = 25;
                    if (choice <= Attack)
                    {
                        return 1; // Attack
                    }
                    else
                    {
                        return 2; // Defend
                    }
                }
                else //Attack or Special Move
                {
                    Attack = 25;
                    Defend = 75;
                    if (choice <= Attack)
                    {
                        return 1; // Attack
                    }
                    else
                    {
                        return 2; // Defend
                    }
                }
            }
        }

        public int RespectChoices(int PlayersChoice, int ComputersChoice, int PlayerInflicted)
        {
            int ComputerInflicted = 0; // Placeholder for damage inflicted by computer
            Console.Clear();
            int Pinflict = 0; //Round up after any reductions/defense
            int Cinflict = 0; //Round up after any reductions/defense
            //Logic to respect the choices made by the player and computer
            //This is where the actual game mechanics would be implemented based on the choices made
            Console.WriteLine($"Player chose: {PlayersChoice}");
            Console.WriteLine($"Computer chose: {ComputersChoice}");
            int TypeDiff = Party[MemberUsed].PartyMember.ReturnTypeDifference(Opponent.ReturnType()); // Defend
            switch (PlayersChoice)
            {
                case 1: // Player Attack
                    PlayerInflicted = Party[MemberUsed].PartyMember.Attack();
                    if (ComputersChoice == 1) // Computer Attack
                    {
                        Console.WriteLine("Both players attacked!");
                        ComputerInflicted = Opponent.Attack();
                        Pinflict = PlayerInflicted;

                    }
                    else if (ComputersChoice == 2) // Computer Defend
                    {
                        Console.WriteLine("Player attacked, but computer defended!");
                        ComputerInflicted = 0; // Dmg dealt is 0 for computer since it defended

                        float ReducedDMGTaken = PlayerInflicted * 100 / (100 + Opponent.ReturnDefense());
                        Pinflict = (int)Math.Round(ReducedDMGTaken); // Round to nearest even int (42.5 = 42, 43.5 = 44)
                    }

                    // Check for type advantage and adjust damage accordingly

                    if (TypeDiff == 1) // Player has advantage
                    {
                        Console.WriteLine("Player has a type advantage!");
                        Pinflict *= 2; // Double damage for type advantage
                        ComputerInflicted /= 2; // Half damage for computer's type disadvantage (0/2 = 0)
                    }
                    else if (TypeDiff == -1) // Computer has advantage
                    {
                        Console.WriteLine("Computer has a type advantage!");
                        Pinflict /= 2; // Half damage for type disadvantage
                        ComputerInflicted *= 2; // Double damage for computer's type advantage (0*2 = 0)
                    }
                    Cinflict = ComputerInflicted; // No reduction for computer since it defended

                    //Breaking out
                    break;

                case 2: // Player Defend
                    PlayerInflicted = 0; // Defend
                    if (ComputersChoice == 1) // Computer Attack
                    {
                        Console.WriteLine("Computer attacked, but player defended!");
                        ComputerInflicted = Opponent.Attack();
                        float ReducedDMGTaken = ComputerInflicted * 100 / (100 + Party[MemberUsed].PartyMember.ReturnDefense());
                        Cinflict = (int)Math.Round(ReducedDMGTaken); // Round to nearest even int (42.5 = 42, 43.5 = 44)
                    }
                    else if (ComputersChoice == 2) // Computer Defend
                    {
                        Console.WriteLine("Both players defended!");
                        Cinflict = 0; // Dmg dealt is 0 for computer since it defended
                    }

                    // Check for type advantage and adjust damage accordingly

                    if (TypeDiff == 1) // Player has advantage
                    {
                        Console.WriteLine("Player has a type advantage!");
                        PlayerInflicted *= 2; // Double damage for type advantage
                        Cinflict /= 2; // Half damage for computer's type disadvantage
                    }
                    else if (TypeDiff == -1) // Computer has advantage
                    {
                        Console.WriteLine("Computer has a type advantage!");
                        PlayerInflicted /= 2; // Half damage for type disadvantage
                        Cinflict *= 2; // Double damage for computer's type advantage
                    }
                    Pinflict = PlayerInflicted; // No reduction for player since it defended
                    //Breaking out
                    break;


                case 3: // Player Special Move
                    PlayerInflicted = Party[MemberUsed].PartyMember.SpecialMove(1);
                    if (ComputersChoice == 1) // Computer Attack
                    {
                        Console.WriteLine("Player used a special move, and computer attacked!");
                        ComputerInflicted = Opponent.Attack();
                        Pinflict = PlayerInflicted;
                    }
                    else if (ComputersChoice == 2) // Computer Defend
                    {
                        Console.WriteLine("Player used a special move, but computer defended!");
                        ComputerInflicted = 0; // Dmg dealt is 0 for computer since it defended
                        float ReducedDMGTaken = PlayerInflicted * 100 / (100 + Opponent.ReturnDefense());
                        Pinflict = (int)Math.Round(ReducedDMGTaken); // Round to nearest even int (42.5 = 42, 43.5 = 44)
                    }

                    // Check for type advantage and adjust damage accordingly

                    if (TypeDiff == 1) // Player has advantage
                    {
                        Console.WriteLine("Player has a type advantage!");
                        Pinflict *= 2; // Double damage for type advantage
                        ComputerInflicted /= 2; // Half damage for computer's type disadvantage
                    }
                    else if (TypeDiff == -1) // Computer has advantage
                    {
                        Console.WriteLine("Computer has a type advantage!");
                        Pinflict /= 2; // Half damage for type disadvantage
                        ComputerInflicted *= 2; // Double damage for computer's type advantage
                    }
                    Cinflict = ComputerInflicted; //Player didnt block so no reduction for computer
                    //Breaking out
                    break;
                default:
                    throw new InvalidOperationException("Invalid player choice. Choices must be 1 (Attack), 2 (Defend), or 3 (Special Move).");
            }
            int battleResult = DealNTakeDamage(Pinflict, Cinflict);
            if (battleResult == 1)
            {
                Console.WriteLine("You have won the battle!");
            }
            else if (battleResult == 2)
            {
                Console.WriteLine("{0} have lost the battle!", Party[MemberUsed].PartyMember.ReturnName());


            }
            Console.Clear();
            if (battleResult == 1) //We won the battle, so we can log the choices and damage inflicted then exit the method
            {
                FightTXT.LogChoices(Party[MemberUsed].PartyMember.ReturnName(), PlayersChoice, Pinflict, ComputersChoice, Cinflict, 1); // Log the battle result to the ClassTXT instance
                return 11; // Return a special value to indicate that the battle is over with Player victory
            }
            else if (AllDead())
            {
                FightTXT.LogChoices(Party[MemberUsed].PartyMember.ReturnName(), PlayersChoice, Pinflict, ComputersChoice, Cinflict, 2); // Log the battle result to the ClassTXT instance
                return 12; // Return a special value to indicate that the battle is over with Player defeat
            }
            FightTXT.LogChoices(Party[MemberUsed].PartyMember.ReturnName(), PlayersChoice, Pinflict, ComputersChoice, Cinflict); // Log the choices to the ClassTXT instance
            return 0; //Game Continues, no one has won yet
        }

        public bool AllDead()
        {
            foreach (var member in Party)
            {
                if (member.PartyMember.IsAlive())
                {
                    return false; // At least one party member is alive
                }
            }
            return true; // All party members are dead
        }

        public int DealNTakeDamage(int Pinflict, int Cinflict)
        {
            if (Pinflict >= 0) //Player inflicted damage
            {
                int EnemyDefeated = Opponent.TakeHit(Pinflict);
                if (EnemyDefeated == 1)
                {
                    Console.WriteLine("You have defeated the enemy!");
                    return 1; // Enemy defeated
                }
            }
            if (Cinflict >= 0) //Computer inflicted damage
            {
                int PlayerDefeated = Party[MemberUsed].PartyMember.TakeHit(Cinflict); //1 is dead, 0 is alive
                if (PlayerDefeated == 1)
                {
                    Console.WriteLine("{0} have been defeated by the enemy!", Party[MemberUsed].PartyMember.ReturnName());
                    return 2; // Player defeated
                }
            }
            Thread.Sleep(5000);
            return 0; //Return if Computer is dead or Player is dead, 0 neither, 1 enemy defeated, 2 player defeated

        }

    }
}
