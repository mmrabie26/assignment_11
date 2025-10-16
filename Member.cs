using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_10
{
    class Member
    {
        public int id { get; set; }
        public string name { get; set; }
        public MemberShipType memberShip { get; set; }
        public DateTime joinDate { get; set; }

        public Member(int id, string name, MemberShipType memberShip, DateTime joinDate)
        {
            this.id = id;
            this.name = name;
            this.memberShip = memberShip;
            this.joinDate = joinDate;
        }

        public override string ToString()
        {
            return $"ID: {id}, Name: {name}, Membership Type: {memberShip}, Join Date: {joinDate.ToShortDateString()}";
        }

    }
}
