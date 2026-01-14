using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_defaultConstructorUsage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            employee obj = new employee();//this is one obejcet
            obj.displayempinfo();
            employee obj1 = new employee();//this second object
            obj1.displayempinfo();
//for every object same values will assigned in the default constructor.
            employee obj2 = new employee();//this is 3rd object 
            obj2.displayempinfo();
            Console.ReadLine();
        }
    }
}
