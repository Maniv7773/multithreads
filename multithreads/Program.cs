using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace multithreads
{
    class myclass
    {
        internal void mymethod()
        {
            for (int i = 0; i <= 10; i++)
            {
                Console.WriteLine(Thread.CurrentThread.Name + " = " + i);
            }
        }
    }
        internal class Program
    {
        static void Main(string[] args)
        {
            myclass myobject = new myclass();
            Thread t1 = new Thread(myobject.mymethod);
            Thread t2 = new Thread(myobject.mymethod);
            t1.Name = "ABC";
            t2.Name = "XYZ";
            t1.Start();
            t2.Start();
            //t1.Join();
            //t2.Join();
            Console.WriteLine("All threads completed.");
        }
    }
}
