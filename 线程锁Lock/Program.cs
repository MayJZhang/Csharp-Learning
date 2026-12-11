using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace 线程锁Lock
{
    internal class Program
    {
        static int M = 0;
        static readonly object TLock = new object();//锁头
        static void Main(string[] args)
        {
            Task tk1 = Task.Run(() => { Add(1); });
            Task tk2 = Task.Run(() => { Add(2); });
            Task tk3 = Task.Run(() => { Add(3); });
            Console.ReadLine();
        }

        public static void Add(string str)
        {
            Console.WriteLine($"**********{str}**********");
            M += 10;
            Task.Delay(2000).Wait();
            Console.WriteLine($"{str}的线程ID：{Thread.CurrentContext.ContextID};M={M}");
        }

        public static void Add(int i)
        {
            //lock 语句 - 确保对共享资源的独占访问
            lock (TLock) // 用同一个引用类型的值作为 锁头
            {   //每次会确保只有一个线程访问，其它线程在排队
                M += 1;                
            }
            Task.Delay(2000).Wait();
            Console.WriteLine($"tk{i}的线程ID：{Thread.CurrentContext.ContextID};M={M}");
        }
    }
}
