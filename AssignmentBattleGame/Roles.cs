using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace AssignmentBattleGame
{

    //<summary>
    // 6 Different Classes for the player to choose from, each with their own unique stats and abilities.
    // 6 Types of elements roles can be strong weak or neutral against defined by the TypeDifferences array.
    // Types are defined as follows: 0 = No Element, 1 = Fire, 2 = Water, 3 = Nature, 4 = Dark, 5 = Light
    // Typing only occurs during the Characters Special Move
    //</summary>



    public interface IRoles
    {
        int Attack();
        int SpecialMove(int skip);
        int TakeHit(int DMGTaken);
        string ReturnName();
        string ReturnClass();
        int ReturnHP();
        bool NeedHealing();
        void Heal(int HealAmount);
        void LevelUp(int HowMuch);
        int ReturnID();
        int ReturnAttack();
        int ReturnDefense();
        int ReturnTypeDifference(int Type);
        bool IsAlive();
    }

    public abstract class BaseHuman //Base attributes for inheritance
    {
        bool SpecialMoveUsed;
        int ID { get; set; }
        int ClassJob { get; set; }
        string Name { get; set; }
        int TotalHP { get; set; } //Max HP for all classes
        int HP { get; set; }
        int PowerPercentage { get; set; } //base 5% for low upto 25% for high attack classes
        int DefensePercentage { get; set; } //base 5% for low upto 25% for high defense classes
        double Level = 0; //Level 1 base level when created, Range: Lv 1 to Lv 5 so at lv 5 Low Stats: 25% upto 125% High Stats
        double PowerScaling { get; set; } //Defines how much the Power scale with level: Percentage buff max 50%
        double DefenseScaling { get; set; } //Defines how much the Defense scale with level: Percentage Reduction
        int SPCount = 0; //How many turns til ready for Special Move
        int[] TypeDifferences = new int[6] { 0, 0, 0, 0, 0, 0 }; //0 = neutral, 1 = strong, -1 = weak
        public BaseHuman(int id, string name, int classes, int SPCount_)
        {
            SpecialMoveUsed = false;
            ID = id;
            Name = name;
            ClassJob = classes;
            SPCount = SPCount_;
            switch (classes)
            {
                // Types are defined as follows: 0 = No Element, 1 = Fire, 2 = Water, 3 = Nature, 4 = Dark, 5 = Light
                case 1://hunter
                    HP = 50;
                    PowerScaling = 12.5;
                    DefenseScaling = 2.5;
                    TypeDifferences = new int[6] { 1, 0, -1, 1, 1, 0 }; //Strong against Fire and Dark, Weak against Water
                    break;
                case 2://Priest
                    HP = 150;
                    PowerScaling = 2.5;
                    DefenseScaling = 12.5;
                    TypeDifferences = new int[6] { 0, 0, 0, 0, 0, 0 }; //No Type Differences as it is a support class
                    break;
                case 3://Warlock
                    HP = 75;
                    PowerScaling = 12.5;
                    DefenseScaling = 10;
                    TypeDifferences = new int[6] { 1, -1, 1, 1, 0, 1 }; //Strong against Water, Nature and Light, Weak against Fire
                    break;
                case 4://Paladin
                    HP = 200;
                    PowerScaling = 5;
                    DefenseScaling = 15;
                    TypeDifferences = new int[6] { 1, 1, 1, 1, 1, 0 }; //Strong against all but Light
                    break;
                case 5://Rogue
                    HP = 100;
                    PowerScaling = 15;
                    DefenseScaling = 0.5;
                    TypeDifferences = new int[6] { 1, -1, -1, 1, 1, 1 }; //Strong against Nature, Dark and Light, Weak against Fire and Water
                    break;
                case 6://Monk
                    HP = 150;
                    PowerScaling = 7.5;
                    DefenseScaling = 7.5;
                    TypeDifferences = new int[6] { 0, -1, -1, 1, 1, 0 }; //Strong against Nature and Dark, Weak against Fire and Water
                    break;
                default: //No more Classes Found
                    HP = 100;
                    PowerScaling = 2.5;
                    DefenseScaling = 2.5;
                    TypeDifferences = new int[6] { 0, 0, 0, 0, 0, 0 }; //Base Class no Type Differences
                    break;
            }
            TotalHP = HP;
            LevelUp(1);
        }
        public void SetStats()
        {
            double PValue = (Level * 0.02 * PowerScaling) * 100; //Base 10% power + 2% power scaling by level
            double DValue = (Level * 0.02 * DefenseScaling) * 100; //Base 10% dmg reduction scaling by 2% by level
            PowerPercentage = (int)PValue;
            DefensePercentage = (int)DValue;
            // * 100 turns from decimal to percentage (0.25 to 25%)
        }
        public void LevelUp(int HowMuch)
        {
            Level += HowMuch; //Lvs up by input
            SetStats();
        }
        public bool LoseHP(int DMG)
        {
            HP -= DMG;
            return HP <= 0; // Returns true if HP is 0 or less, indicating the character has been defeated
        }
        public bool IsAlive()
        {
            return HP >= 1;
        }
        public string ReturnName()
        {
            return Name;
        }

        public string ReturnClass()
        {
            switch (ClassJob)
            {
                case 1:
                    return "Hunter";
                case 2:
                    return "Priest";
                case 3:
                    return "Warlock";
                case 4:
                    return "Paladin";
                case 5:
                    return "Rogue";
                case 6:
                    return "Monk";
                default:
                    return "Unknown Class";
            }
        }
        public int ReturnHP()
        {
            return HP;
        }
        public int ReturnTotalHP()
        {
            return TotalHP;
        }
        public int ReturnID()
        {
            return ID;
        }
        public int ReturnAttack()
        {
            return PowerPercentage;
        }
        public int ReturnDefense()
        {
            return DefensePercentage;
        }
        public abstract int Attack();
        public abstract int SpecialMove(int skip);

        public bool NeedHealing()
        {
            return (ReturnHP() < ReturnTotalHP());
        }
        public void Heal(int HealAmount)
        {
            if (HP + HealAmount > ReturnHP()) //Max HP is 150 for all classes
            {
                HP = ReturnTotalHP();
            }
            else
            {
                HP += HealAmount;
            }
        }

        public int ReturnTypeDifference(int Type)
        {
            if (Type < 0 || Type > 6)
            {
                throw new ArgumentOutOfRangeException(nameof(Type), "Type must be between 0 and 5.");
            }
            return TypeDifferences[Type];
        }

        public bool UsedSpecialMove()
        {
            if (!SpecialMoveUsed)
            {
                SpecialMoveUsed = true;
                return false;
            }
            return true;
        }
    }


    public class Hunter : BaseHuman, IRoles //Bowman 
    {
        int ID { get; set; }
        public Hunter(int id, string name, int classes) : base(id, name, classes, 3) //Class 1
        {
            // Types are defined as follows: 0 = No Element, 1 = Fire, 2 = Water, 3 = Nature, 4 = Dark, 5 = Light
            //Type differences are 0 = strong 1 = neutral 2 = weak 3 = Strong 4 = strong 5 = neutral
            //Low HP,   High Power,     Low Defense
            // 50hp        25%+         5% dmg reduc 
        }
        public override int Attack()
        {
            Console.WriteLine("Hunter attacks!");
            int DamageDealt = 20 * (1 + ReturnAttack() / 100); //Base Attack 20 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 20 * (1 + Power%)
        }
        public int TakeHit(int DMGTaken)
        {
            Console.WriteLine("Hunter takes damage!");
            return LoseHP(DMGTaken) ? 1 : 0;
        }
        public override int SpecialMove(int skip)
        {
            if (skip == 0)
            {
                if (UsedSpecialMove())
                {
                    return -100; //Test for already used
                }
            }
            Console.WriteLine("Hunter uses Flaming Arrow scorching the skies!");
            int DamageDealt = 50 * (1 + ReturnAttack() / 100); //Base Attack 50 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 50 * (1 + Power%)
        }
    }


    public class Priest : BaseHuman, IRoles //Healer
    {
        public Priest(int id, string name, int classes) : base(id, name, classes, 6) //Class 2
        {
            // Types are defined as follows: 0 = No Element, 1 = Fire, 2 = Water, 3 = Nature, 4 = Dark, 5 = Light
            //Doenst have Type Differences as it is a support class and Special Move is a heal
            //Mid HP,   Low Power,     High Defense
            // 150hp        5%+         25% dmg reduc 
        }
        public override int Attack()
        {
            Console.WriteLine("Priest attacks!");
            int DamageDealt = 20 * (1 + ReturnAttack() / 100); //Base Attack 20 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 20 * (1 + Power%)
        }
        public int TakeHit(int DMGTaken)
        {
            Console.WriteLine("Priest takes damage!");
            return LoseHP(DMGTaken) ? 1 : 0;
        }
        public override int SpecialMove(int skip) //6 Turns until ready
        {
            if (skip == 0)
            {
                if (UsedSpecialMove())
                {
                    return -100; //Test for already used
                }
            }
            Console.WriteLine("Priest uses Holy Light to heal the party!");
            return -1; //Negative value indicates Priest heals instead of dealing damage
        }
    }


    public class Warlock : BaseHuman, IRoles //Mage
    {
        public Warlock(int id, string name, int classes) : base(id, name, classes, 4) //Class 3
        {
            // Types are defined as follows: 0 = No Element, 1 = Fire, 2 = Water, 3 = Nature, 4 = Dark, 5 = Light
            //Type differences are 0 = strong 1 = weak 2 = Strong 3 = Strong 4 = neutral 5 = Strong
            //Low HP,   High Power,     High Defense
            // 75hp        25%+         20% dmg reduc 
        }
        public override int Attack()
        {
            Console.WriteLine("Warlock attacks!");
            int DamageDealt = 20 * (1 + ReturnAttack() / 100); //Base Attack 20 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 20 * (1 + Power%)
        }
        public int TakeHit(int DMGTaken)
        {
            Console.WriteLine("Warlock takes damage!");
            return LoseHP(DMGTaken) ? 1 : 0;
        }
        public override int SpecialMove(int skip)
        {
            if (skip == 0)
            {
                if (UsedSpecialMove())
                {
                    return -100; //Test for already used
                }
            }
            Console.WriteLine("Warlock uses Shadow Bolt to strike the enemy!");
            int DamageDealt = 50 * (1 + ReturnAttack() / 100); //Base Attack 50 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 50 * (1 + Power%)
        }
    }


    public class Paladin : BaseHuman, IRoles //Tank
    {
        //4 turns until Special Move is ready
        public Paladin(int id, string name, int classes) : base(id, name, classes, 4) //Class 4
        {
            // Types are defined as follows: 0 = No Element, 1 = Fire, 2 = Water, 3 = Nature, 4 = Dark, 5 = Light
            //Type differences are 0 = strong 1 = Strong 2 = Strong 3 = Strong 4 = strong 5 = neutral
            //High HP,   Low Power,     High Defense
            // 200hp        10%+         30% dmg reduc
        }
        public override int Attack()
        {
            Console.WriteLine("Paladin attacks!");
            int DamageDealt = 20 * (1 + ReturnAttack() / 100); //Base Attack 20 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 20 * (1 + Power%)
        }
        public int TakeHit(int DMGTaken)
        {
            Console.WriteLine("Paladin takes damage!");
            return LoseHP(DMGTaken) ? 1 : 0;
        }
        public override int SpecialMove(int skip)
        {
            if (skip == 0)
            {
                if (UsedSpecialMove())
                {
                    return -100; //Test for already used
                }
            }
            Console.WriteLine("Paladin uses Divine Shield to crush his foes!");
            int DamageDealt = 50 * (1 + ReturnAttack() / 100); //Base Special Move 50 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 50 * (1 + Power%)
        }
    }


    public class Rogue : BaseHuman, IRoles //DPS
    {   //Weapon Daggers
        public Rogue(int id, string name, int classes) : base(id, name, classes, 2) //Class 5
        {
            // Types are defined as follows: 0 = No Element, 1 = Fire, 2 = Water, 3 = Nature, 4 = Dark, 5 = Light
            //Type differences are 0 = Strong 1 = Weak 2 = Weak 3 = Strong 4 = strong 5 = Strong
            //Low HP,   High Power,     Low Defense
            // 100hp        30%+         1% dmg reduc
        }
        public override int Attack()
        {
            Console.WriteLine("Rogue attacks!");
            int DamageDealt = 20 * (1 + ReturnAttack() / 100); //Base Attack 20 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 20 * (1 + Power%)
        }
        public int TakeHit(int DMGTaken)
        {
            Console.WriteLine("Rogue takes damage!");
            return LoseHP(DMGTaken) ? 1 : 0;
        }
        public override int SpecialMove(int skip) //2 Turns until ready
        {
            if (skip == 0)
            {
                if (UsedSpecialMove())
                {
                    return -100; //Test for already used
                }
            }
            Console.WriteLine("Rogue uses Shadow Step to strike the enemy!");
            int DamageDealt = 50 * (1 + ReturnAttack() / 100); //Base Special Move 50 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 20 * (1 + Power%)
        }
    }


    public class Monk : BaseHuman, IRoles //Support/DPS
    {   //Weapon Fists
        public Monk(int id, string name, int classes) : base(id, name, classes, 5) //Class 6
        {
            // Types are defined as follows: 0 = No Element, 1 = Fire, 2 = Water, 3 = Nature, 4 = Dark, 5 = Light
            //Type differences are 0 = neutral 1 = Weak 2 = Weak 3 = Strong 4 = strong 5 = neutral
            //Mid HP,   Mid Power,     Mid Defense
            // 150hp        15%+         15% dmg reduc
        }
        public override int Attack()
        {
            Console.WriteLine("Monk attacks!");

            int DamageDealt = 20 * (1 + ReturnAttack() / 100); //Base Attack 20 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");
            return DamageDealt; //Base Attack 20 * (1 + Power%)
        }
        public int TakeHit(int DMGTaken)
        {
            Console.WriteLine("Monk takes damage!");
            return LoseHP(DMGTaken) ? 1 : 0;
        }
        public override int SpecialMove(int skip) //5 Turns until ready
        {
            if (skip == 0)
            {
                if (UsedSpecialMove())
                {
                    return -100; //Test for already used
                }
            }
            Console.WriteLine("Monk uses Chi Strike to strike the enemy and heals half the damage dealt!");
            int DamageDealt = 50 * (1 + ReturnAttack() / 100); //Base Special Move 50 * (1 + Power%)
            Console.WriteLine("Deals " + DamageDealt + " damage to the enemy!");

            int HealAmount = DamageDealt / 2; //Heal for half the damage dealt
            Console.WriteLine($"Monk heals for {HealAmount} HP!");
            Heal(HealAmount);
            return DamageDealt;
        }
    }

}
