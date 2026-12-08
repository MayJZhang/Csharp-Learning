using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic04_Function
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //new Function_Delegate();

            new Function_Event();

            Console.WriteLine(DateTime.Now.ToChineseDate());
        }
    }
}
