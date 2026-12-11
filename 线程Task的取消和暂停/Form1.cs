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

namespace 线程Task的取消和暂停
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Task tk;
        CancellationTokenSource _cts;//取消令牌（控制Task取消）
        //等待中线程控制，继续或停止，true为保持，false为停止
        ManualResetEvent _mre = new ManualResetEvent(true);
        /// <summary>
        /// 开始执行（20秒后自动停止）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {                        
            if (tk == null)
            {
                _cts?.Dispose();
                _cts = new CancellationTokenSource(new TimeSpan(0, 0, 5));
                tk = Task.Run(() =>
                {
                    int num = 0;
                    try
                    {
                        //是否收到取消请求
                        while (!_cts.IsCancellationRequested)
                        {
                            num++;
                            _mre.WaitOne();//放置阻塞点
                            Invoke(new Action(() => { label1.Text = num.ToString(); }));
                            //收到取消请求，抛出操作取消异常
                            _cts.Token.ThrowIfCancellationRequested();
                            _mre.WaitOne();//放置阻塞点
                            Task.Delay(200).Wait();
                        }
                    }
                    catch (Exception)
                    {
                        _cts.Dispose();
                    }
                });
                _cts.Token.Register(() =>
                {
                    MessageBox.Show("收到取消信号后，立刻回调此任务");
                });
            }

        }
        /// <summary>
        /// 手动取消执行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }
        /// <summary>
        /// 手动取消（延迟3秒）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            _cts?.CancelAfter(3000);//3000ms后取消
        }
        /// <summary>
        /// 暂停
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            _mre.Reset();//设为非终止，_mre.WaitOne()阻塞
        }
        /// <summary>
        /// 继续
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click(object sender, EventArgs e)
        {
            _mre.Set();//设为有信号，_mre.WaitOne()不阻塞
        }
    }
}
