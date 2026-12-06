using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentBattleGame
{
    class HumanFactory
    {

        //Party of 4 with 2 extra roles to choose from before adventure begins.
        public IRoles CreateRole(string role, string Name, int _id)
        {
            switch (role)
            {
                case "Hunter":
                    return new Hunter(_id, Name, 1);
                case "Priest":
                    return new Priest(_id, Name, 2);
                case "Warlock":
                    return new Warlock(_id, Name, 3);
                case "Paladin":
                    return new Paladin(_id, Name, 4);
                case "Rogue":
                    return new Rogue(_id, Name, 5);
                case "Monk":
                    return new Monk(_id, Name, 6);
                default:
                    throw new ArgumentException("Invalid role");

            }

        }
    }
}
