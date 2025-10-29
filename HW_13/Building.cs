using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_13
{
    class Building
    {
        // Поля класса
        private string address;
        private double length;
        private double width;
        private double height;

        // Конструктор с 4 параметрами
        public Building(string address, double length, double width, double height)
        {
            this.address = address;
            this.length = length;
            this.width = width;
            this.height = height;
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public double Length
        {
            get { return length; }
            set { length = value; }
        }

        public double Width
        {
            get { return width; }
            set { width = value; }
        }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }

        public string Print()
        {
            string s = $"Адрес: {address} \nДлина: {length} м \nШирина: {width} м \nВысота: {height} м";
            return s;
        }
    }
}
