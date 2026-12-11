using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace 线程Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Thread线程是要向CPU申请的，需要消耗CPU资源
            //而且Thread线程结束后，需要销毁，也要消耗资源

            //Task任务是从 线程池 中调用线程，使用完就让它回到线程池
            //不需要太多资源，线程池中的都是 后台线程
            //官方推荐使用

            #region 开启Task任务方式
            //1、
            /*Task task1 = new Task(() =>
            {
                Console.WriteLine($"当前子线程ID：{Thread.CurrentThread.ManagedThreadId}");
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"当前{i}");
                    Thread.Sleep(200);
                }
            });
            task1.Start();//启动了才执行委托的内容
            Console.WriteLine($"当前主线程ID：{Thread.CurrentThread.ManagedThreadId}");*/
            //控制栏有可能只打印 主线程ID：1 
            //Console.ReadLine();//让主线程阻塞

            //2、
            /*Task task2 =Task.Factory.StartNew(() => //创建并启动
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"当前{i}");
                    Thread.Sleep(200);
                }
                Console.WriteLine($"当前子线程ID：{Thread.CurrentThread.ManagedThreadId}");
            });
            //task2.Start(); // 报错，不能对已开始正在运行的的任务调用start
            Console.WriteLine($"当前主线程ID：{Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep(3000);
            //task2.Start(); // 报错，不能对已完成的任务调用start
            Console.WriteLine("*************************");*/

            //3、
            /*Task.Run(() => //创建并启动
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"当前{i}");
                    Thread.Sleep(200);
                }
                Console.WriteLine($"当前子线程ID：{Thread.CurrentThread.ManagedThreadId}");
            });
            for (int num = 0; num < 10; num++) //主线程for循环
            {
                Console.WriteLine($"num={num}");
                Thread.Sleep(200);
            }
            //两个线程的循环同时进行（并发），不是Task跑完再跑主线程（单线程）
            Console.WriteLine($"当前主线程ID：{Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep(1000); //for循环没跑完就结束主线程。task跟着结束
            Console.WriteLine("**********************");*/

            #endregion

            #region Task输入值，返回值，输入和返回都有
            //输入值
            /*Task task3 = new Task(obj =>
            {
                int n = (int)obj;
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"当前{i}");
                    Thread.Sleep(200);
                }
                Console.WriteLine($"当前子线程ID：{Thread.CurrentThread.ManagedThreadId}");
            }, 10);
            task3.Start();
            Console.WriteLine($"当前主线程ID：{Thread.CurrentThread.ManagedThreadId}");
            Console.ReadLine();*/

            //返回值，要使用泛型Task
            /*Task<int> task4 = new Task<int>(() =>
            {
                int sum = 0;
                for (int i = 0; i < 10; i++)
                {
                    sum += i;
                    Console.WriteLine($"值{sum}");
                    Thread.Sleep(200);
                }
                return sum;
            });
            task4.Start();
            Console.WriteLine($"sum={task4.Result}");//主线程会阻塞在这里
            //需要等task执行完，有result返回才能输出这一行*/
            /*Task<int> intTask = Task.Run(() => //可以根据返回值自动推导出来
            {
                return 20;
            });*/

            //既有输入参也有返回值
            /*Task<int> task5 = new Task<int>(obj =>
            {
                int sum = 0;
                int n = (int)obj;
                for (int i = 0; i < n; i++)
                {
                    sum += i;
                    Console.WriteLine($"值{sum}");
                    Thread.Sleep(200);
                }
                return sum;
            }, 10);
            task5.Start();
            Console.WriteLine($"sum={task5.Result}");*/

            #region 多个线程长时间运行，要使用Sleep避免CPU满负荷
            Task.Run(() => { while (true) {/*刷新IO信号代码*/Thread.Sleep(10); } });
            Task.Run(() => { while (true) {/*刷新IO信号代码*/Thread.Sleep(10); } });
            Task.Run(() => { while (true) {/*刷新IO信号代码*/Thread.Sleep(10); } });
            Task.Run(() => { while (true) {/*刷新IO信号代码*/Thread.Sleep(10); } });
            Task.Run(() => { while (true) {/*刷新IO信号代码*/Thread.Sleep(10); } });
            Console.ReadLine();
            #endregion

            #endregion
        }
    }
}
