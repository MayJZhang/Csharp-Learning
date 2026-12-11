using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 线程Thread
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private CancellationTokenSource _cts;

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            int red = random.Next(0, 256);
            int green = random.Next(0, 256);
            int blue = random.Next(0, 256);
            this.BackColor = Color.FromArgb(red, green, blue);
        }
        /// <summary>
        /// 不开线程让UI线程执行1到100
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnNoThread_Click(object sender, EventArgs e)
        {
            //UI线程（主线程）执行下面代码，5秒内UI干不了其他事
            txt1To100.Clear();
            for (int i = 1; i <= 100; i++) //100*50，5000ms
            {
                txt1To100.AppendText(i + "\r\n");
                Thread.Sleep(50);//模拟耗时动作
            }
        }
        /// <summary>
        /// 开线程执行1到100
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnOpenThread_Click(object sender, EventArgs e)
        {
            Console.WriteLine(Thread.CurrentThread.ManagedThreadId);
            txt1To100.Clear();
            Thread thread = new Thread(async () =>
            {
                Console.WriteLine(Thread.CurrentThread.ManagedThreadId);
                try
                {
                    for (int i = 1; i <= 100; i++)
                    {
                        //对UI控件的 “写入” 操作，必须使用UI线程，否则会出现跨线程异常
                        //txt1To100.AppendText(i + "\r\n"); //会报异常
                        //Console.WriteLine(txt1To100.Text);//读取可以
                        //若要写入，可以使用控件的invoke方法，让执行流回到UI线程
                        Action action = () => { txt1To100.AppendText(i + "\r\n"); };
                        //单独把UI写入操作放回给UI线程操作
                        this.Invoke(new Action(() => { txt1To100.AppendText(i + "\r\n"); }));
                        Thread.Sleep(50);//子线程在做耗时的动作，如果放回UI线程一样卡死
                    }
                }
                catch (Exception)
                {
                    //窗口如果突然关闭，子线程还在执行，txt1To100已经Dispose
                    //会出现无法访问已被释放的资源
                }

            });
            // IsBackground 默认是false所以新建的thread是前台线程
            //如果UI关闭了，但子线程还有延时操作，会导致程序并未真正停止需要等所有前台线程都结束
            thread.IsBackground = true;//将其设为后台线程，后台线程会在前台线程结束时自动结束（UI固定是前台线程）
            thread.Start();
            //_cts = new CancellationTokenSource();
            //var token = _cts.Token;
            //try
            //{
            //    for (int i = 1; i <= 100; i++) //100*50，5000ms
            //    {
            //        //每次都检查，是否被要求取消（比如窗口突然关闭了）
            //        token.ThrowIfCancellationRequested();
            //        // 1. 直接更新 UI。
            //        // 为什么不需要 Invoke 了？因为 await 结束后，代码会自动回到原来的 UI 线程！
            //        txt1To100.AppendText(i + "\r\n");
            //        // 2. 非阻塞等待。
            //        // await Task.Delay(50) 告诉系统：“我要等 50 毫秒，但请把当前 UI 线程释放掉，去处理其他点击或拖动窗口的操作”。
            //        // 50 毫秒后，系统会在底层随便抓一个空闲线程，继续执行后面的循环。
            //        await Task.Delay(50);
            //    }
            //}
            //catch (OperationCanceledException)
            //{
            //    //捕获取消异常，但是什么都不用做
            //    //throw;
            //}

        }
        /// <summary>
        /// 同时执行100到1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSameTime_Click(object sender, EventArgs e)
        {
            txt100To1.Clear();
            txt1To100.Clear();
            Thread th1 = new Thread(() =>
            {
                try
                {
                    for (int i = 1; i <= 100; i++)
                    {
                        Invoke(new Action(() => { txt1To100.AppendText(i + "\r\n"); }));
                        Thread.Sleep(50);
                    }
                }
                catch (Exception)
                { }
            });
            Thread th2 = new Thread(() =>
            {
                try
                {
                    for (int i = 100; i >= 1; i--)
                    {
                        Invoke(new Action(() => { txt100To1.AppendText(i + "\r\n"); }));
                        Thread.Sleep(50);
                    }
                }
                catch (Exception)
                { }
            });

            th1.IsBackground = true;
            th2.IsBackground = true;
            th1.Start();
            th2.Start();
        }
        /// <summary>
        /// 带参数的线程
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnParamThread_Click(object sender, EventArgs e)
        {
            txtDisplayRes1.Clear();

            Thread th = new Thread(state =>
            {
                var data = (List<string>)state;
                try
                {
                    Invoke(new Action(() => { txtDisplayRes1.Text = data[0]; }));
                }
                catch (Exception)
                {

                }
            });
            th.IsBackground = true;
            List<string> obj = new List<string> { "aaa", "bbbb", "cccc" };
            th.Start(obj);//传入参数
        }

        private void btnParamsSend_Click(object sender, EventArgs e)
        {
            txtDisplayRes2.Clear();
            //多个参数封装
            var obj = new { Name = "David", Age = 22, Gender = "男" };

            Thread th = new Thread(state =>
            {
                dynamic data = state;
                try
                {
                    Invoke(new Action(() => { txtDisplayRes2.Text = $"{data.Name}-{data.Age}-{data.Gender}"; }));
                }
                catch (Exception)
                {
                }
            });
            th.IsBackground = true;
            th.Start(obj);//传入参数
        }
    }
}
