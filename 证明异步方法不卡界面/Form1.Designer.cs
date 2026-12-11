namespace 证明异步方法不卡界面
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
            this.btnSameTime = new System.Windows.Forms.Button();
            this.btnOpenThread = new System.Windows.Forms.Button();
            this.txt100To1 = new System.Windows.Forms.TextBox();
            this.txt1To100 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnChangeColor = new System.Windows.Forms.Button();
            this.lblDisplayState = new System.Windows.Forms.Label();
            this.txtHttpJson = new System.Windows.Forms.TextBox();
            this.btnHttpGet = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSameTime
            // 
            this.btnSameTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSameTime.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSameTime.Location = new System.Drawing.Point(890, 512);
            this.btnSameTime.Name = "btnSameTime";
            this.btnSameTime.Size = new System.Drawing.Size(355, 89);
            this.btnSameTime.TabIndex = 17;
            this.btnSameTime.Text = "异步方法（先1到100）\r\n再100到1\r\n";
            this.btnSameTime.UseVisualStyleBackColor = true;
            this.btnSameTime.Click += new System.EventHandler(this.btnSameTime_Click);
            // 
            // btnOpenThread
            // 
            this.btnOpenThread.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenThread.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpenThread.Location = new System.Drawing.Point(108, 512);
            this.btnOpenThread.Name = "btnOpenThread";
            this.btnOpenThread.Size = new System.Drawing.Size(355, 89);
            this.btnOpenThread.TabIndex = 16;
            this.btnOpenThread.Text = "同步方法（先1到100）\r\n再100到1";
            this.btnOpenThread.UseVisualStyleBackColor = true;
            this.btnOpenThread.Click += new System.EventHandler(this.btnOpenThread_Click);
            // 
            // txt100To1
            // 
            this.txt100To1.Location = new System.Drawing.Point(873, 89);
            this.txt100To1.Multiline = true;
            this.txt100To1.Name = "txt100To1";
            this.txt100To1.Size = new System.Drawing.Size(418, 370);
            this.txt100To1.TabIndex = 14;
            // 
            // txt1To100
            // 
            this.txt1To100.Location = new System.Drawing.Point(57, 89);
            this.txt1To100.Multiline = true;
            this.txt1To100.Name = "txt1To100";
            this.txt1To100.Size = new System.Drawing.Size(418, 370);
            this.txt1To100.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(866, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 37);
            this.label2.TabIndex = 12;
            this.label2.Text = "打印100到1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(50, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 37);
            this.label1.TabIndex = 11;
            this.label1.Text = "打印1到100";
            // 
            // btnChangeColor
            // 
            this.btnChangeColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeColor.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnChangeColor.Location = new System.Drawing.Point(1182, 620);
            this.btnChangeColor.Name = "btnChangeColor";
            this.btnChangeColor.Size = new System.Drawing.Size(256, 137);
            this.btnChangeColor.TabIndex = 18;
            this.btnChangeColor.Text = "点我变色";
            this.btnChangeColor.UseVisualStyleBackColor = true;
            this.btnChangeColor.Click += new System.EventHandler(this.btnChangeColor_Click);
            // 
            // lblDisplayState
            // 
            this.lblDisplayState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDisplayState.Location = new System.Drawing.Point(104, 686);
            this.lblDisplayState.Name = "lblDisplayState";
            this.lblDisplayState.Size = new System.Drawing.Size(428, 116);
            this.lblDisplayState.TabIndex = 19;
            this.lblDisplayState.Text = "label3";
            this.lblDisplayState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtHttpJson
            // 
            this.txtHttpJson.Location = new System.Drawing.Point(503, 645);
            this.txtHttpJson.Multiline = true;
            this.txtHttpJson.Name = "txtHttpJson";
            this.txtHttpJson.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtHttpJson.Size = new System.Drawing.Size(673, 449);
            this.txtHttpJson.TabIndex = 20;
            // 
            // btnHttpGet
            // 
            this.btnHttpGet.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnHttpGet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHttpGet.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnHttpGet.ForeColor = System.Drawing.SystemColors.Control;
            this.btnHttpGet.Location = new System.Drawing.Point(556, 464);
            this.btnHttpGet.Name = "btnHttpGet";
            this.btnHttpGet.Size = new System.Drawing.Size(256, 137);
            this.btnHttpGet.TabIndex = 21;
            this.btnHttpGet.Text = "每日一言";
            this.btnHttpGet.UseVisualStyleBackColor = false;
            this.btnHttpGet.Click += new System.EventHandler(this.btnHttpGet_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1450, 1054);
            this.Controls.Add(this.btnHttpGet);
            this.Controls.Add(this.txtHttpJson);
            this.Controls.Add(this.lblDisplayState);
            this.Controls.Add(this.btnChangeColor);
            this.Controls.Add(this.btnSameTime);
            this.Controls.Add(this.btnOpenThread);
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

        private System.Windows.Forms.Button btnSameTime;
        private System.Windows.Forms.Button btnOpenThread;
        private System.Windows.Forms.TextBox txt100To1;
        private System.Windows.Forms.TextBox txt1To100;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnChangeColor;
        private System.Windows.Forms.Label lblDisplayState;
        private System.Windows.Forms.TextBox txtHttpJson;
        private System.Windows.Forms.Button btnHttpGet;
    }
}

