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
                txt1To100.AppendText(i+"\r\n");
                Thread.Sleep(50);//模拟耗时动作
            }
        }
        /// <summary>
        /// 开线程执行1到100
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOpenThread_Click(object sender, EventArgs e)
        {
            txt1To100.Clear();
            Thread thread = new Thread(() =>
            {
                
                for (int i = 1; i <= 100; i++) //100*50，5000ms
                {
                    //对UI控件的 “写入” 操作，必须使用UI线程，否则会出现跨线程异常
                    //txt1To100.AppendText(i + "\r\n"); 会报异常
                    //Console.WriteLine(txt1To100.Text);//读取可以
                    //若要写入，可以使用控件的invoke方法，让执行流回到UI线程
                    //Action action = () => { txt1To100.AppendText(i + "\r\n"); };
                    // 单独把UI写入操作放回给UI线程操作
                    this.Invoke(new Action(() => { txt1To100.AppendText(i + "\r\n"); }));

                    Thread.Sleep(50);//子线程在做耗时的动作，如果放回UI线程一样卡死
                }
            });
            thread.Start();
        }
    }
}
