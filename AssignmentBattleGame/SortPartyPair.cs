using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml.Linq;

namespace AssignmentBattleGame
{
    public class SortPartyPair<TKey, TID, THP, TAttack, TDefense>
    {
        public TKey PartyMember { get; set; } //Class
        public TID ID { get; set; } //ID
        public THP HP { get; set; } //Hp
        public TAttack Attack { get; set; } //Attack
        public TDefense Defense { get; set; } //Defense

        public SortPartyPair(TKey partyMember, TID ID_, THP HP_, TAttack Attack_, TDefense Defense_)
        {
            PartyMember = partyMember;
            ID = ID_;
            HP = HP_;
            Attack = Attack_;
            Defense = Defense_;
        }

    }
}
