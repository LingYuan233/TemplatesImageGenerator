using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Text;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using _Process = System.Diagnostics.Process;

namespace TemplatesImageGenerator
{
    public class ImagesProcess
    {
        string[] inputPath;
        string outputPath;
        Color color;
        string fontName;
        FontStyle fontStyle;
        int fontSize;

        Form1 mainForm;
        bool autoClose;

        int targetWidth = 768;
        int targetHeight = 768;
        ControlProgress progress;

        List<Bitmap> bitmapList;
        Bitmap BlankBitmap;
        List<List<Bitmap>> bitmapMatrix;

        public ImagesProcess(string[] inputPath, string outputPath, Color color, string fontName, FontStyle fontStyle, Form1 mainForm, bool autoClose)
        {
            //构造函数
            this.inputPath = inputPath;
            this.outputPath = outputPath;
            this.color = color;
            this.fontName = fontName;
            this.fontStyle = fontStyle;
            this.mainForm = mainForm;

            progress = new ControlProgress(mainForm);
            fontSize = 50;
            this.autoClose = autoClose;
        }

        public void Process()
        {
            progress.SetLabel("开始处理");
            Bitmap endImg = MainProcess(inputPath);
            progress.SetLabel("处理完成");
            Release();
            endImg.Save(outputPath);

            DialogResult dr = MessageBox.Show("导出成功，点击确定在资源管理器中定位图片", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (dr == DialogResult.OK)
            {
                //定位
                _Process.Start("explorer.exe", $"/select,\"{outputPath}\"");
            }
            if (autoClose)
            {
                Application.Exit();
            }
            
        }
        public void Release()
        {
            //释放资源
            foreach (Bitmap bitmap in bitmapList)
            {
                bitmap.Dispose();
            }
            bitmapList = null;
            bitmapMatrix = null;
            BlankBitmap = null;

            GC.Collect();
        }

        private Bitmap MainProcess(string[] fileNames)
        {
            //遍历filenames

            bitmapList = new List<Bitmap>();


            int _processImage = 0;
            progress.InitProgressBar();
            foreach (string fileName in fileNames)
            {
                Bitmap bm = new Bitmap(fileName);
                Bitmap bitmap = ResizeBitmap(bm);

                DrawCenteredText(fileName, bitmap, new Font(fontName, fontSize, fontStyle), new SolidBrush(color) );

                bitmapList.Add(bitmap);

                _processImage++;

                progress.SetLabel($"处理图片中...\t{_processImage}/{fileNames.Length}");
                progress.SetProgressBar(CalcProgress(_processImage, fileNames.Length));
            }
            progress.EndProgressBar();

            ConvertToMatrix(bitmapList);

            // 创建一个大的空白的透明的图像
            Size BlankBitmapSize = CalculateBlankImageSize(bitmapMatrix);
            progress.SetLabel($"成图尺寸：\t{BlankBitmapSize}");

            Thread.Sleep(500);

            BlankBitmap = new Bitmap(BlankBitmapSize.Width, BlankBitmapSize.Height);

            DrawBitmaps(BlankBitmap, bitmapMatrix, fileNames.Length);


            return BlankBitmap;

        }



        // 剩余：接着按照矩阵将bitmap排列粘贴进一个大bitmap，后将大bitmap保存


        private Size CalculateBlankImageSize(List<List<Bitmap>> bitmaps)
        {

            //计算总高
            List<int> h = new List<int>();
            foreach (List<Bitmap> bitmap in bitmaps)
            {
                //一行
                List<int> _h = new List<int>();
                foreach (Bitmap bm in bitmap)
                {

                    Debug.WriteLine(bm==null?"y":"n");
                    _h.Add(bm.Height);
                }
                h.Add(_h.Max());
            }


            //计算总宽
            List<int> w = new List<int>();
            foreach (List<Bitmap> bitmap in bitmaps)
            {
                // 一行
                int _w = 0;
                foreach (Bitmap bm in bitmap)
                {
                    // 一个
                    _w += bm.Width;
                }
                w.Add(_w);
            }

            //赋值
            int TotalW = w.Max();
            int TotalH = h.Sum();

            //Console.WriteLine("总高："+TotalH);
            //Console.WriteLine("总宽："+TotalW);

            return new Size(TotalW, TotalH);
        }


        private void ConvertToMatrix(List<Bitmap> bitmapList)
        {
            int size = (int)(Math.Sqrt(bitmapList.Count) + 1);

            bitmapMatrix = new List<List<Bitmap>>();
            int totalBitmaps = bitmapList.Count;

            // 计算行数
            int rows = totalBitmaps / size;
            if (totalBitmaps % size != 0)
            {
                rows++; // 如果不能整除，则需要额外的一行
            }

            // 填充矩阵
            for (int i = 0; i < rows; i++)
            {
                List<Bitmap> rowList = new List<Bitmap>();

                for (int j = 0; j < size && (i * size + j) < totalBitmaps; j++)
                {
                    // 计算索引并填充矩阵
                    int index = i * size + j;
                    rowList.Add(bitmapList[index]);
                }

                // 添加一行到矩阵
                bitmapMatrix.Add(rowList);
            }
        }


        private void DrawCenteredText(string filename, Bitmap bitmap, Font font, Brush brush)
        {
            try
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    string fn = Path.GetFileNameWithoutExtension(filename);
                    string info = $"{fn.Split('-')[0]}牌\n{fn.Split('-')[1]}\n{fn.Split('-')[2]}+";
                    // 获取文本的大小
                    SizeF textSize = graphics.MeasureString(info, font);

                    // 计算水平居中和垂直正下方的位置
                    float x = (bitmap.Width - textSize.Width) / 2;
                    float y = bitmap.Height - textSize.Height;

                    // 绘制文本
                    graphics.DrawString(info, font, brush, x, y);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.StackTrace}");
            }
        }


        private Bitmap ResizeBitmap(Bitmap originalBitmap)
        {
            try
            {
                // 计算等比例缩放后的宽高
                float aspectRatio = (float)originalBitmap.Width / originalBitmap.Height;
                int newWidth = targetWidth;
                int newHeight = (int)(targetWidth / aspectRatio);

                if (newHeight > targetHeight)
                {
                    newHeight = targetHeight;
                    newWidth = (int)(targetHeight * aspectRatio);
                }

                Bitmap scaledBitmap = new Bitmap(newWidth, newHeight);

                using (Graphics graphics = Graphics.FromImage(scaledBitmap))
                {
                    // 设置缩放模式为高质量
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = SmoothingMode.HighQuality;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // 计算缩放后的矩形区域
                    Rectangle destRect = new Rectangle(0, 0, newWidth, newHeight);

                    // 绘制缩放后的 Bitmap
                    graphics.DrawImage(originalBitmap, destRect);
                }

                //绘制结束后释放原图资源
                originalBitmap.Dispose();

                return scaledBitmap;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
                return null; 
            }
        }

        private void DrawBitmaps(Bitmap blankBitmap, List<List<Bitmap>> bitmapMatrix, int cut)
        {
            using (Graphics g = Graphics.FromImage(blankBitmap))
            {
                int x = 0;
                int y = 0;

                int count = 0;

                progress.InitProgressBar();

                foreach (List<Bitmap> row in bitmapMatrix)
                {
                    int _y = 0;
                    foreach (Bitmap bitmap in row)
                    {
                        if (bitmap != null)
                        {
                            g.DrawImage(bitmap, x, y);
                            x += bitmap.Width;
                            _y = bitmap.Height < _y ? _y : bitmap.Height;
                            count++;

                            progress.SetLabel($"绘制图片... {count}/{cut}  X:{x} Y:{y}");
                            progress.SetProgressBar(CalcProgress(count, cut));
                            Thread.Sleep(100);
                        }
                    }

                    x = 0; // 重置 X 位置
                    y += _y; // 移至下一行的 Y 位置
                }
                progress.EndProgressBar();
            }
        }

        private void Log(object obj)
        {
            Console.WriteLine(obj.ToString());
        }

        private int CalcProgress(int a, int b)
        {
            return (int)((double)a / (double)b * 100);
        }

    }

    class ControlProgress
    {
        private ProgressBar progressBar;
        private Label label;
        private GroupBox groupBox;

        public ControlProgress(Form1 mainForm)
        {
            groupBox = mainForm.groupBox1;
            progressBar = mainForm.progress;
            label = mainForm.progressLabel;

            groupBox.Visible = true;
        }

        // 初始化进度条
        public void InitProgressBar()
        {
            progressBar.Invoke(new Action(() =>
            {
                progressBar.Value = 0;
                label.Text = string.Empty;
            }));
            
        }

        // 进度条设置值
        public void SetProgressBar(int  value)
        {
            progressBar.Invoke(new Action(() =>
            {
                progressBar.Value = value;
            }));
        }

        // 结束进度条
        public void EndProgressBar()
        {
            InitProgressBar();
        }

        //设置标注文本
        public void SetLabel(object obj)
        {
            label.Invoke(new Action(() =>
            {
                label.Text = obj.ToString();
            }));
        }
    }
}
