namespace TemplatesImageGenerator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.inputDirPath = new System.Windows.Forms.TextBox();
            this.inputBtn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.imageViewer = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.outoputBtn = new System.Windows.Forms.Button();
            this.outputFilePath = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.imagesList = new System.Windows.Forms.ListBox();
            this.label6 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.fontViewer = new System.Windows.Forms.RichTextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.colorViewer = new System.Windows.Forms.PictureBox();
            this.progress = new System.Windows.Forms.ProgressBar();
            this.progressLabel = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.imageViewer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorViewer)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 21);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(283, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "请指定输入文件夹：";
            // 
            // inputDirPath
            // 
            this.inputDirPath.Font = new System.Drawing.Font("宋体", 10F);
            this.inputDirPath.Location = new System.Drawing.Point(296, 21);
            this.inputDirPath.Name = "inputDirPath";
            this.inputDirPath.ReadOnly = true;
            this.inputDirPath.Size = new System.Drawing.Size(308, 30);
            this.inputDirPath.TabIndex = 1;
            // 
            // inputBtn
            // 
            this.inputBtn.Font = new System.Drawing.Font("宋体", 12F);
            this.inputBtn.Location = new System.Drawing.Point(610, 12);
            this.inputBtn.Name = "inputBtn";
            this.inputBtn.Size = new System.Drawing.Size(80, 47);
            this.inputBtn.TabIndex = 2;
            this.inputBtn.Text = "浏览";
            this.inputBtn.UseVisualStyleBackColor = true;
            this.inputBtn.Click += new System.EventHandler(this.inputBtn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10F);
            this.label2.Location = new System.Drawing.Point(33, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(209, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "当前仅支持.png和.jpg";
            // 
            // imageViewer
            // 
            this.imageViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imageViewer.Location = new System.Drawing.Point(1052, 312);
            this.imageViewer.Name = "imageViewer";
            this.imageViewer.Size = new System.Drawing.Size(200, 200);
            this.imageViewer.TabIndex = 5;
            this.imageViewer.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1101, 279);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 30);
            this.label3.TabIndex = 6;
            this.label3.Text = "图片：";
            // 
            // outoputBtn
            // 
            this.outoputBtn.Font = new System.Drawing.Font("宋体", 12F);
            this.outoputBtn.Location = new System.Drawing.Point(610, 84);
            this.outoputBtn.Name = "outoputBtn";
            this.outoputBtn.Size = new System.Drawing.Size(80, 47);
            this.outoputBtn.TabIndex = 9;
            this.outoputBtn.Text = "浏览";
            this.outoputBtn.UseVisualStyleBackColor = true;
            this.outoputBtn.Click += new System.EventHandler(this.outoputBtn_Click);
            // 
            // outputFilePath
            // 
            this.outputFilePath.Font = new System.Drawing.Font("宋体", 10F);
            this.outputFilePath.Location = new System.Drawing.Point(296, 96);
            this.outputFilePath.Name = "outputFilePath";
            this.outputFilePath.ReadOnly = true;
            this.outputFilePath.Size = new System.Drawing.Size(308, 30);
            this.outputFilePath.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(44, 96);
            this.label4.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(253, 30);
            this.label4.TabIndex = 7;
            this.label4.Text = "请指定保存路径：";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(808, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(163, 30);
            this.label5.TabIndex = 10;
            this.label5.Text = "图片列表：";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1087, 753);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(142, 61);
            this.button1.TabIndex = 11;
            this.button1.Text = "导出";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // imagesList
            // 
            this.imagesList.Font = new System.Drawing.Font("宋体", 13F);
            this.imagesList.FormattingEnabled = true;
            this.imagesList.ItemHeight = 26;
            this.imagesList.Location = new System.Drawing.Point(763, 62);
            this.imagesList.Name = "imagesList";
            this.imagesList.Size = new System.Drawing.Size(257, 758);
            this.imagesList.TabIndex = 12;
            this.imagesList.SelectedIndexChanged += new System.EventHandler(this.imagesList_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(127, 181);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(163, 30);
            this.label6.TabIndex = 0;
            this.label6.Text = "选择字体：";
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("宋体", 12F);
            this.button2.Location = new System.Drawing.Point(610, 164);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(80, 47);
            this.button2.TabIndex = 12;
            this.button2.Text = "浏览";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // fontViewer
            // 
            this.fontViewer.Location = new System.Drawing.Point(296, 155);
            this.fontViewer.Name = "fontViewer";
            this.fontViewer.ReadOnly = true;
            this.fontViewer.Size = new System.Drawing.Size(308, 74);
            this.fontViewer.TabIndex = 13;
            this.fontViewer.Text = "";
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("宋体", 12F);
            this.button3.Location = new System.Drawing.Point(610, 281);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(80, 47);
            this.button3.TabIndex = 15;
            this.button3.Text = "浏览";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(67, 287);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(223, 30);
            this.label7.TabIndex = 14;
            this.label7.Text = "选择字体颜色：";
            // 
            // colorViewer
            // 
            this.colorViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.colorViewer.Location = new System.Drawing.Point(296, 262);
            this.colorViewer.Name = "colorViewer";
            this.colorViewer.Size = new System.Drawing.Size(308, 74);
            this.colorViewer.TabIndex = 16;
            this.colorViewer.TabStop = false;
            // 
            // progress
            // 
            this.progress.Location = new System.Drawing.Point(11, 82);
            this.progress.Name = "progress";
            this.progress.Size = new System.Drawing.Size(534, 42);
            this.progress.TabIndex = 17;
            // 
            // progressLabel
            // 
            this.progressLabel.AutoSize = true;
            this.progressLabel.Location = new System.Drawing.Point(18, 38);
            this.progressLabel.Name = "progressLabel";
            this.progressLabel.Size = new System.Drawing.Size(133, 30);
            this.progressLabel.TabIndex = 18;
            this.progressLabel.Text = "等待任务";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.progressLabel);
            this.groupBox1.Controls.Add(this.progress);
            this.groupBox1.Enabled = false;
            this.groupBox1.Location = new System.Drawing.Point(49, 673);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(555, 141);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("宋体", 9F);
            this.label8.Location = new System.Drawing.Point(12, 830);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(305, 18);
            this.label8.TabIndex = 20;
            this.label8.Text = "Ver 1.0 Made By 凌源 (3363128028)";
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.richTextBox1.Location = new System.Drawing.Point(19, 360);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.Size = new System.Drawing.Size(724, 307);
            this.richTextBox1.TabIndex = 21;
            this.richTextBox1.Text = resources.GetString("richTextBox1.Text");
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("宋体", 12F);
            this.checkBox1.Location = new System.Drawing.Point(1052, 719);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(204, 28);
            this.checkBox1.TabIndex = 22;
            this.checkBox1.Text = "完成后自动关闭";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 857);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.colorViewer);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.fontViewer);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.imagesList);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.inputDirPath);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.outoputBtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.inputBtn);
            this.Controls.Add(this.imageViewer);
            this.Controls.Add(this.outputFilePath);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("宋体", 15F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "TemplatesImageGenerator";
            ((System.ComponentModel.ISupportInitialize)(this.imageViewer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorViewer)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox inputDirPath;
        private System.Windows.Forms.Button inputBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox imageViewer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button outoputBtn;
        private System.Windows.Forms.TextBox outputFilePath;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox imagesList;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.RichTextBox fontViewer;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox colorViewer;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.ProgressBar progress;
        public System.Windows.Forms.Label progressLabel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}

