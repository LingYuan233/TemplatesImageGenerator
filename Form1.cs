using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Runtime.CompilerServices;

namespace TemplatesImageGenerator
{
    public partial class Form1 : Form
    {

        string inputPath = "";
        string outputPath = "";
        Font font = null;
        Color color = Color.Black;
        Thread ProcessThread;

        public Form1()
        {
            InitializeComponent();

            FillColor();
            font = DefaultFont;
        }

        private void inputBtn_Click(object sender, EventArgs e)
        {
            // 输入文件夹
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                //显示并保存
                inputPath = fbd.SelectedPath;
                inputDirPath.Text = inputPath;
                ShowImageList(inputPath);
            }
        }



        private void ShowImageList(string path)
        {
            string[] imageExtensions = { ".jpg", ".png" };

            // 使用Directory.GetFiles方法获取指定文件夹下的所有文件路径
            // 并使用LINQ进行过滤
            string[] allFiles = Directory.GetFiles(path);
            string[] imagePaths = allFiles.Where(file => imageExtensions.Contains(Path.GetExtension(file).ToLower())).ToArray();

            foreach (string file in imagePaths)
            {
                string _p = Path.GetFileName(file);
                string p = Path.GetFileNameWithoutExtension(file);
                if (MatchPattern(Path.GetFileNameWithoutExtension(file)))
                {
                    imagesList.Items.Add(_p);
                }
                else
                {
                    if (MessageBox.Show($"文件名'{p}'可能有问题，确定要继续吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        imagesList.Items.Add(_p);
                    }
                    else
                    {
                        imagesList.Items.Clear();
                        inputPath = "";
                        inputDirPath.Text = "";
                        break;
                    }
                }
            }

        }

        private void FillColor()
        {
            int w = colorViewer.Width;
            int h = colorViewer.Height;
            Bitmap bm = new Bitmap(w, h);
            for (int x = 0; x < w; x++)
            {
                for(int y = 0; y < h; y++)
                {
                    bm.SetPixel(x, y, color);
                }
            }
            colorViewer.Image = bm;
            bm = null;
            GC.Collect();
        }

        private void imagesList_SelectedIndexChanged(object sender, EventArgs e)
        {
            //选中某一项，显示图片
            if (imagesList.Items.Count == 0)
            {
                return;
            }

            string path = Path.Combine(inputPath, imagesList.SelectedItem.ToString());
            Debug.WriteLine($"{path}");
            Bitmap bitmap = new Bitmap(path);
            imageViewer.Image = bitmap;
            imageViewer.SizeMode = PictureBoxSizeMode.Zoom;
            bitmap = null;
            GC.Collect();
        }

        private void outoputBtn_Click(object sender, EventArgs e)
        {
            //选择保存路径
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "保存文件";
            sfd.DefaultExt = "png";
            sfd.Filter = "PNG 图片|*.png";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string savePath = sfd.FileName;
                outputPath = savePath;
                outputFilePath.Text = savePath;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //设置字体
            FontDialog fontDialog = new FontDialog();
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                font = fontDialog.Font;
                fontViewer.Font = font;
                fontViewer.Text = $"字体: {font.Name}, 尺寸:{font.Size}, 效果:{font.Style}";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //选择颜色
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                color = cd.Color;
                FillColor();
            }
        }

        private void Export()
        {
            //导出开始
            if (string.IsNullOrEmpty(outputPath) ||
                string.IsNullOrEmpty(inputPath))
            {
                return;
            }

            MessageBox.Show("即将开始导出，请留意内存占用", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

            List<string> path = new List<string>();
            double tMB = 0;
            foreach (string s in imagesList.Items)
            {
                string p = Path.Combine(inputPath, s);
                tMB += new FileInfo(p).Length / 1024.0 / 1024.0;
                path.Add(p);
            }
            Debug.WriteLine($"占用总大小：{tMB}");
            bool autoClose = checkBox1.Checked;
            ImagesProcess proc = new ImagesProcess(path.ToArray(), outputPath, color, font.Name, font.Style, this, autoClose);

            ThreadStart t = new ThreadStart(proc.Process);
            ProcessThread = new Thread(t);
            ProcessThread.Start();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Export();
            }
            catch (OutOfMemoryException oome)
            {
                MessageBox.Show($"内存不足，请释放内存后重试\n{oome.Message}", "出错啦", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private bool MatchPattern(string ipt)
        {
            // 定义正则表达式模式
            string pattern = @"^[a-zA-Z0-9\u4E00-\u9FA5]+-[a-zA-Z0-9\u4E00-\u9FA5]+-[a-zA-Z0-9\u4E00-\u9FA5]+$";

            // 使用Regex.IsMatch方法检查是否匹配
            return Regex.IsMatch(ipt, pattern);
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
