using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai2
{
     class Program
    {
        static void Main(string[] args)
        {
            //Thêm 1 ly cà phê cơ bản
            ICoffee myCoffee = new Coffee();
            Console.WriteLine("Gia 1 ly cf co ban: " + myCoffee.Cost());

            //Thêm sữa
            ICoffee myCoffeeWithMilk = new MilkDecorator(myCoffee);
            Console.WriteLine("Gia ca phe them sua: " + myCoffeeWithMilk.Cost());

            //Thêm đường
            ICoffee myCoffeeWithSugar = new SugarDecorator(myCoffee);
            Console.WriteLine("Gia ca phe them duong: " + myCoffeeWithSugar.Cost());

            //Thêm sữa và đường
            ICoffee myCoffeeWithMilkAndSugar = new SugarDecorator(myCoffeeWithMilk);
            Console.WriteLine("Gia ca phe them sua va duong: " + myCoffeeWithMilkAndSugar.Cost());

            ICoffee myCoffeeWithSalt = new SaltDecorator(myCoffee);
            Console.WriteLine("Gia ca phe them muoi: " + myCoffeeWithSalt.Cost());
        }
    }
}
