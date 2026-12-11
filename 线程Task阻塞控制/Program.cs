using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace 线程Task阻塞控制
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AutoResetEvent mre1 = new AutoResetEvent(false);
            AutoResetEvent mre2 = new AutoResetEvent(false);
            AutoResetEvent mre3 = new AutoResetEvent(false);
            #region Task的阻塞控制

            #region Wait方法，用来阻塞线程。让所在位置线程等待
            /*Task tk2 = new Task(() =>
            {
                Console.WriteLine($"当前线程tk2");
                Thread.Sleep(1000);
                Console.WriteLine("线程tk2执行完毕");
            });
            Task tk1 = new Task(() =>
            {
                Console.WriteLine($"当前线程tk1");
                //tk2.Wait();//阻塞tk1线程，等tk2执行完毕再继续往下执行
                Thread.Sleep(2000);
                Console.WriteLine("线程tk1执行完毕----");
            });
            tk1.Start();
            tk2.Start();
            //tk1.Wait();//阻塞主线程，等待tk1执行完毕再继续往下执行
            Console.WriteLine("主线程执行完毕");*/
            //Task.WaitAll(tk1, tk2); //等待指定的所有线程完成
            //Task.WaitAny(tk1, tk2); //只要有线程完成就放行

            //
            /*Task tk3 = Task.WhenAll(tk1, tk2).ContinueWith(tk =>
            {
                Console.WriteLine($"当前线程tk3的线程ID是：{Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(3000);
                Console.WriteLine("线程tk3执行完毕");
            });

            Console.WriteLine("主线程执行完毕222");
            Console.ReadLine();*/
            #endregion

            #region AutoResetEvent(自动复位事件)
            Task tk4 = Task.Run(() =>
            {
                try
                {
                    for (int i = 0; i < 5; i++)
                    {
                        mre1.WaitOne();//类似放行一个脉冲后再次阻塞
                        Console.WriteLine("AAA");
                        mre2.Set();
                        //mre1.Reset();//不需要手动复位
                    }
                }
                catch (Exception)
                {

                }
            });
            Task tk5 = Task.Run(() =>
            {
                try
                {
                    for (int i = 0; i < 5; i++)
                    {
                        mre2.WaitOne();
                        Console.WriteLine("BBB");
                        mre3.Set();
                        //mre2.Reset();
                    }
                }
                catch (Exception)
                {

                }
            });
            Task tk6 = Task.Run(() =>
            {
                try
                {
                    for (int i = 0; i < 5; i++)
                    {
                        mre3.WaitOne();
                        Console.WriteLine("CCC");
                        mre1.Set();
                        //mre3.Reset();
                    }
                }
                catch (Exception)
                {

                }
            });
            mre1.Set();
            Console.ReadLine();
            #endregion

            #endregion
        }
    }
}
