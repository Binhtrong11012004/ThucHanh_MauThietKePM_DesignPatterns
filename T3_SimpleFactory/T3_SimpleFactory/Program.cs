using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3_SimpleFactory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("*** Simple Factory Pattern Demo***\n");
            IAnimal preferredType = null;
            ISimpleFactory simpleFactory = new SimpleFactory();
            #region The code region that will vary based on users preference            
            preferredType = simpleFactory.CreateAnimal();
            #endregion


            #region The codes that do not change frequently
            preferredType.Speak();
            preferredType.Action();
            #endregion
                                                                                                                                                                                                    
            Console.ReadKey();
        }
    }
}
