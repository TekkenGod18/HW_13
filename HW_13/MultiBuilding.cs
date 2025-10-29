using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_13
{
    sealed class MultiBuilding : Building
    {
        private int floors;

        public MultiBuilding(string address, double length, double width, double height, int floors)
            : base(address, length, width, height)
        {
            this.floors = floors;
        }

        public int Floors
        {
            get { return floors; }
            set { floors = value; }
        }

        public string Print()
        {          
            string result = base.Print();
            result += $"{ floors}";
            return result;
        }
    }
}
