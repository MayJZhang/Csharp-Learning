namespace 线程Thread
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt1To100 = new System.Windows.Forms.TextBox();
            this.txt100To1 = new System.Windows.Forms.TextBox();
            this.txtDisplayRes1 = new System.Windows.Forms.TextBox();
            this.txtDisplayRes2 = new System.Windows.Forms.TextBox();
            this.btnNoThread = new System.Windows.Forms.Button();
            this.btnParamThread = new System.Windows.Forms.Button();
            this.btnOpenThread = new System.Windows.Forms.Button();
            this.btnParamsSend = new System.Windows.Forms.Button();
            this.btnSameTime = new System.Windows.Forms.Button();
            this.btnChangeColor = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(53, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "打印1到100";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(869, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "打印100到1";
            // 
            // txt1To100
            // 
            this.txt1To100.Location = new System.Drawing.Point(60, 101);
            this.txt1To100.Multiline = true;
            this.txt1To100.Name = "txt1To100";
            this.txt1To100.Size = new System.Drawing.Size(418, 370);
            this.txt1To100.TabIndex = 2;
            // 
            // txt100To1
            // 
            this.txt100To1.Location = new System.Drawing.Point(876, 101);
            this.txt100To1.Multiline = true;
            this.txt100To1.Name = "txt100To1";
            this.txt100To1.Size = new System.Drawing.Size(418, 370);
            this.txt100To1.TabIndex = 3;
            // 
            // txtDisplayRes1
            // 
            this.txtDisplayRes1.Location = new System.Drawing.Point(60, 698);
            this.txtDisplayRes1.Multiline = true;
            this.txtDisplayRes1.Name = "txtDisplayRes1";
            this.txtDisplayRes1.Size = new System.Drawing.Size(418, 171);
            this.txtDisplayRes1.TabIndex = 4;
            // 
            // txtDisplayRes2
            // 
            this.txtDisplayRes2.Location = new System.Drawing.Point(513, 698);
            this.txtDisplayRes2.Multiline = true;
            this.txtDisplayRes2.Name = "txtDisplayRes2";
            this.txtDisplayRes2.Size = new System.Drawing.Size(418, 171);
            this.txtDisplayRes2.TabIndex = 5;
            // 
            // btnNoThread
            // 
            this.btnNoThread.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNoThread.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnNoThread.Location = new System.Drawing.Point(80, 477);
            this.btnNoThread.Name = "btnNoThread";
            this.btnNoThread.Size = new System.Drawing.Size(355, 89);
            this.btnNoThread.TabIndex = 6;
            this.btnNoThread.Text = "不开线程1到100";
            this.btnNoThread.UseVisualStyleBackColor = true;
            this.btnNoThread.Click += new System.EventHandler(this.btnNoThread_Click);
            // 
            // btnParamThread
            // 
            this.btnParamThread.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnParamThread.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnParamThread.Location = new System.Drawing.Point(80, 603);
            this.btnParamThread.Name = "btnParamThread";
            this.btnParamThread.Size = new System.Drawing.Size(355, 89);
            this.btnParamThread.TabIndex = 7;
            this.btnParamThread.Text = "带参数的线程";
            this.btnParamThread.UseVisualStyleBackColor = true;
            this.btnParamThread.Click += new System.EventHandler(this.btnParamThread_Click);
            // 
            // btnOpenThread
            // 
            this.btnOpenThread.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenThread.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpenThread.Location = new System.Drawing.Point(513, 477);
            this.btnOpenThread.Name = "btnOpenThread";
            this.btnOpenThread.Size = new System.Drawing.Size(355, 89);
            this.btnOpenThread.TabIndex = 8;
            this.btnOpenThread.Text = "开线程执行1到100";
            this.btnOpenThread.UseVisualStyleBackColor = true;
            this.btnOpenThread.Click += new System.EventHandler(this.btnOpenThread_Click);
            // 
            // btnParamsSend
            // 
            this.btnParamsSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnParamsSend.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnParamsSend.Location = new System.Drawing.Point(513, 603);
            this.btnParamsSend.Name = "btnParamsSend";
            this.btnParamsSend.Size = new System.Drawing.Size(355, 89);
            this.btnParamsSend.TabIndex = 9;
            this.btnParamsSend.Text = "多个参数传递";
            this.btnParamsSend.UseVisualStyleBackColor = true;
            this.btnParamsSend.Click += new System.EventHandler(this.btnParamsSend_Click);
            // 
            // btnSameTime
            // 
            this.btnSameTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSameTime.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSameTime.Location = new System.Drawing.Point(939, 477);
            this.btnSameTime.Name = "btnSameTime";
            this.btnSameTime.Size = new System.Drawing.Size(355, 89);
            this.btnSameTime.TabIndex = 10;
            this.btnSameTime.Text = "同时执行1到100\r\n和100到1";
            this.btnSameTime.UseVisualStyleBackColor = true;
            this.btnSameTime.Click += new System.EventHandler(this.btnSameTime_Click);
            // 
            // btnChangeColor
            // 
            this.btnChangeColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeColor.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnChangeColor.Location = new System.Drawing.Point(1114, 686);
            this.btnChangeColor.Name = "btnChangeColor";
            this.btnChangeColor.Size = new System.Drawing.Size(256, 137);
            this.btnChangeColor.TabIndex = 11;
            this.btnChangeColor.Text = "点我变色";
            this.btnChangeColor.UseVisualStyleBackColor = true;
            this.btnChangeColor.Click += new System.EventHandler(this.btnChangeColor_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1440, 891);
            this.Controls.Add(this.btnChangeColor);
            this.Controls.Add(this.btnSameTime);
            this.Controls.Add(this.btnParamsSend);
            this.Controls.Add(this.btnOpenThread);
            this.Controls.Add(this.btnParamThread);
            this.Controls.Add(this.btnNoThread);
            this.Controls.Add(this.txtDisplayRes2);
            this.Controls.Add(this.txtDisplayRes1);
            this.Controls.Add(this.txt100To1);
            this.Controls.Add(this.txt1To100);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt1To100;
        private System.Windows.Forms.TextBox txt100To1;
        private System.Windows.Forms.TextBox txtDisplayRes1;
        private System.Windows.Forms.TextBox txtDisplayRes2;
        private System.Windows.Forms.Button btnNoThread;
        private System.Windows.Forms.Button btnParamThread;
        private System.Windows.Forms.Button btnOpenThread;
        private System.Windows.Forms.Button btnParamsSend;
        private System.Windows.Forms.Button btnSameTime;
        private System.Windows.Forms.Button btnChangeColor;
    }
}

