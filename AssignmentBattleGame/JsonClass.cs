using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentBattleGame
{
    class JsonClass //used to store the data from/for the JSON file into a class for easier access
    {
        public List<IRoles> party = new List<IRoles>();
        public int partycount { get; set; }
        public int Diff { get; set; }
        public bool isBoss { get; set; }

        public Enemy Opponent;
        public int Turns { get; set; }
        public ClassTXT FightTXT;

        public JsonClass(List<IRoles> Party_, int partycount_, int Diff_, bool isBoss_, Enemy Opponent_, int Turns_, ClassTXT FightTXT_)
        {
            party = Party_;
            partycount = partycount_;
            Diff = Diff_;
            isBoss = isBoss_;
            Opponent = Opponent_;
            Turns = Turns_;
            FightTXT = FightTXT_;
        }
    }
}
