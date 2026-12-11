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

namespace 线程Thread相关操作
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Thread th;
        /// <summary>
        /// 开始执行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            if (th == null || th?.ThreadState == ThreadState.Aborted)
            {
                th = new Thread(() =>
                {
                    try
                    {
                        int num = 0;
                        while (true)
                        {
                            num++;
                            //使用按钮的触发，不会出现访问已释放组件的异常
                            Invoke(new Action(() =>
                            {
                                label2.Text = num.ToString();
                            }));
                            Thread.Sleep(200);
                        }
                    }
                    catch (Exception)
                    {
                    }
                })
                {
                    IsBackground = true
                };
                th.Start();
            }
        }

        /// <summary>
        /// 暂停执行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        [Obsolete]
        private void button2_Click(object sender, EventArgs e)
        {
            th?.Suspend();
        }
        /// <summary>
        /// 继续执行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            th?.Resume();
        }
        /// <summary>
        /// 终止执行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            th?.Abort();
        }
    }
}
