using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 证明异步方法不卡界面
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 同步方法（先1到100）再100到1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOpenThread_Click(object sender, EventArgs e)
        {
            txt1To100.Clear();
            txt100To1.Clear();
            lblDisplayState.Text = "开始执行1到100";
            for (int i = 1; i <= 100; i++)
            {
                txt1To100.AppendText(i + "\r\n");
                Thread.Sleep(50);
            }
            lblDisplayState.Text = "开始执行100到1";
            for (int i = 100; i >= 1; i--)
            {
                txt100To1.AppendText(i + "\r\n");
                Thread.Sleep(50);
            }
            lblDisplayState.Text = "执行完毕";
        }
        /// <summary>
        /// 异步方法（先1到100）再100到1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnSameTime_Click(object sender, EventArgs e)
        {
            txt1To100.Clear();
            txt100To1.Clear();
            await print1To100Async();
            await Task.Delay(1000);//中间间隔一秒
            await print100To1Async();
            lblDisplayState.Text = "执行完毕";
        }

        private async Task print100To1Async()
        {
            lblDisplayState.Text = "开始执行100到1";
            await Task.Run(async () =>
            {
                for (int i = 1; i <= 100; i++)
                {
                    Invoke(new Action(() =>
                    {
                        txt100To1.AppendText(i + "\r\n");
                    }));
                    await Task.Delay(50);
                }
            });
        }

        private async Task print1To100Async()
        {
            lblDisplayState.Text = "开始执行1到100";
            await Task.Run(async () =>
            {
                for (int i = 1; i <= 100; i++)
                {
                    Invoke(new Action(() =>
                    {
                        txt1To100.AppendText(i + "\r\n");
                    }));
                    await Task.Delay(50);
                }
            });
        }

        /// <summary>
        /// Handles the button click event and changes the color.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void btnChangeColor_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            int red = random.Next(0, 256);
            int green = random.Next(0, 256);
            int blue = random.Next(0, 256);
            this.BackColor = Color.FromArgb(red, green, blue);
        }

        private async void btnHttpGet_Click(object sender, EventArgs e)
        {
            //防止重复点击
            btnHttpGet.Enabled = false;
            btnHttpGet.Text = "稍等……";
            txtHttpJson.Clear();
            try
            {
                //发起Http请求（异步），使用await，当前UI线程会被释放
                string url = "https://v1.hitokoto.cn/";
                string JsonResponse = await new HttpClient().GetStringAsync(url);

                //请求完成后，代码会根据上下文自动切回UI线程

                //解析Json
                if (JsonResponse != null)
                {
                    txtHttpJson.AppendText(JsonResponse);
                    btnHttpGet.Text = "获取成功";
                }
            }
            catch (HttpRequestException ex)
            {
                //捕获网络异常
                btnHttpGet.Text = $"{ex.Message},再试一次";
            }
            catch(Exception ex)
            {
                btnHttpGet.Text = $"{ex.Message},再试一次";
            }
            finally
            {
                btnHttpGet.Enabled = true;
            }
        }
    }

    //class 
}
