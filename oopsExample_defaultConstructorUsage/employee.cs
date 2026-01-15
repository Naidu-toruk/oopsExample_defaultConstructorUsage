using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_defaultConstructorUsage
{
    internal class employee
    {
        int eno;//instance variables created for storing the data.
        string ename;
        int esal;
        /*synatx of constructor
         accessmodifier classname()
         {
         
          }
         */
        public employee()//default constructor or parameterless constructor. or userdefined default constructor
        {
            eno = 123;//assign some deafult value
            ename = "rama";//assign some deafult value
            esal = 1000;//assign some deafult value
        }
        public void displayempinfo()
        {
            Console.WriteLine("emp no is:" + eno);
            Console.WriteLine("emp name is:" + ename);
            Console.WriteLine("salry is:" + esal);
        }
    }
}
