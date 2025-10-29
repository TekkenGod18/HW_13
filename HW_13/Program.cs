using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_13
{
    internal class Program
    {
        static void Main(string[] args)
        {           
            Console.WriteLine("=====");
            //string a = "Keeer";
            //double b = 2; 
            //double c = 3;
            //double d = 4;
            //int e = 5;
            MultiBuilding multibuilding = new MultiBuilding("Keeer", 2, 3, 4, 5);
            multibuilding.Print();
            Console.ReadKey();

            //MultiBuilding multiBuilding = new MultiBuilding(Мира", 100, 40, 60, 16);
            //multiBuilding.Print();
            //Console.ReadKey();

            //multiBuilding.Address = "ул. Новая, 5";
            //multiBuilding.Floors = 2;
            //multiBuilding.Print();
            //Console.ReadKey();

            Console.ReadKey();
        }
    }
}
