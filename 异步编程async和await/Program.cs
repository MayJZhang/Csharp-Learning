using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace 异步编程async和await
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine($"主线程ID：{Thread.CurrentThread.ManagedThreadId}");
            await Method();
            //Task<int> tk = Method2();
            //int res = await tk;
            int res = await Method2(); //等价写法

            Console.WriteLine($"---主线程ID：{Thread.CurrentThread.ManagedThreadId}");
        }

        public static async Task Method()
        {
            /*Task tk = Task.Run(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine("Method1");
                }
                Console.WriteLine($"for循环线程ID：{Thread.CurrentThread.ManagedThreadId}");
            });
            tk.Wait();*/ //这里的等待是阻塞主线程的。执行流（线程）停在这个位置
            await Task.Run(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine("Method1");
                }
                Console.WriteLine($"for循环线程ID：{Thread.CurrentThread.ManagedThreadId}");
            });
            Console.WriteLine($"Method线程ID：{Thread.CurrentThread.ManagedThreadId}");
        }

        public static async Task<int> Method2()
        {
            await Task.Run(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"{i}----Method2");
                }
                Console.WriteLine($"0~9循环线程ID：{Thread.CurrentThread.ManagedThreadId}");
            });
            await Task.Run(() =>
            {
                for (int i = 20; i > 10; i--)
                {
                    Console.WriteLine($"{i}----Method2");
                }
                Console.WriteLine($"20~11循环线程ID：{Thread.CurrentThread.ManagedThreadId}");
            });
            return 66;
        }
    }

}
