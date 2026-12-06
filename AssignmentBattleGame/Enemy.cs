using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentBattleGame
{
    class Enemy
    {
        private int ID { get; set; }
        private int HP { get; set; }
        private int Type { get; set; }
        private int Power { get; set; }
        private int Defense { get; set; }
        private int Level { get; set; } = 0;

        public Enemy(int ID_, int HP_, int Type_, int Level_)
        {
            ID = ID_;
            HP = HP_; //1000 HP
            Type = Type_; //Type 0 = No Element, Type 1 = Fire, Type 2 = Water, Type 3 = Earth (High Defense) , Type 4, Type 5, Type 6
            Level = Level_;
            setStats(Level_, Type_);
        }

        public Enemy(int ID_, int HP_, int Type_, int Level_, bool IsBoss_)
        {   //FOR BOSS ENEMIES ONLY
            ID = ID_;
            HP = HP_ * 3; //Triple HP for Boss
            Type = Type_; //Type 0 = No Element, Type 1 = Fire, Type 2 = Water, Type 3 = Earth (High Defense) , Type 4, Type 5, Type 6
            Level = Level_;
            setStats(Level_ * 2, Type_);
            //Double stats for Boss
        }

        public int ReturnType()
        {
            return Type;
        }
        public int ReturnHP()
        {
            return HP;
        }
        public int ReturnDefense()
        {
            return Defense;
        }
        public void setStats(int Level_, int Type_)
        {   //Max Lvl 10 = 110 for best stats(*10), 60 for mid stats(*5), 30 for worst stats(*2)
            //which translates to 55% block, 30% block, 15% block
            //or 20DMG * (1+55%) = 31DMG, 20DMG * (1+30%) = 26DMG, 20DMG * (1+15%) = 23DMG
            switch (Type_)
            {
                //Base stats 10 : 10
                case 1: //Fire (High dmg low defense)
                    Power = 10 + (Level_ * 10);
                    Defense = 10 + (Level_ * 2);
                    break;
                case 2://Water (Mid Mid)
                    Power = 10 + (Level_ * 5);
                    Defense = 10 + (Level_ * 5);
                    break;
                case 3://Nature (High defense low dmg)
                    Power = 10 + (Level_ * 2);
                    Defense = 10 + (Level_ * 10);
                    break;
                case 4://Dark (High dmg mid defense)
                    Power = 10 + (Level_ * 10);
                    Defense = 10 + (Level_ * 5);
                    break;
                case 5://Light (Mid dmg high defense)
                    Power = 10 + (Level_ * 5);
                    Defense = 10 + (Level_ * 10);
                    break;
                default: //No Element (Base Stats) aka 0
                    Power = 10 + (Level_ * 1);
                    Defense = 10 + (Level_ * 1);
                    break;
            }
        }

        public int Attack() //Every Attack
        {
            Console.WriteLine("Enemy attacks!");
            return 20 * (1 + (Power / 100)); //Base Attack 20 * (1 + Power%)
        }

        public int TakeHit(int DMGTaken)
        {
            if (HP - DMGTaken <= 0)
            {
                Console.WriteLine("Enemy has been defeated!");
                return 1;
            }
            HP -= DMGTaken;
            Console.WriteLine($"Enemy takes {DMGTaken} points of damage!");
            return 0;
        }
    }
    class BossEnemy : Enemy
    {
        public BossEnemy(int ID_, int HP_, int Type_, int Level_, bool IsBoss_) : base(ID_, HP_, Type_, Level_, IsBoss_)
        {
            //Double stats for Boss
            //Triple HP for Boss
        }
    }
}
