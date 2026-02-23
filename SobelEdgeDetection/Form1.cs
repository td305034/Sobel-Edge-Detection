using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SobelEdgeDetection
{
    unsafe public partial class Form1 : Form
    {
        private List<Measurement> jsonData = new List<Measurement>();
        public string appPath = AppDomain.CurrentDomain.BaseDirectory;
        public string selectedImagePath;

        public Bitmap bmp;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        [DllImport("SobelCpp.dll")]
        public static extern void sobel(IntPtr pixelData, IntPtr resultData, int width, int height, int stride);
        [DllImport("SobelAsm.dll")]
        static extern void sobelAsm(IntPtr pixelData, IntPtr resultData, int width, int height, int stride);
        public delegate void SobelDelegate(IntPtr pixelData, IntPtr resultData, int width, int height, int stride);


        private void runSobel(bool CppBoxCheck, bool AsmBoxCheck, int threadsNum)
        {
            bmp?.Dispose();
            bmp = new Bitmap(selectedImagePath);

            Bitmap grayBmp = convertTo8BitGrayscale(bmp);

            SobelDelegate sobelDelegate = null;
            string functionName = "";
            if (CppBoxCheck)
            {
                sobelDelegate = sobel;
                functionName = "Cpp";
            }
            else if (AsmBoxCheck)
            {
                sobelDelegate = sobelAsm;
                functionName = "Asembler";
            }
            else
                throw new InvalidOperationException();

            int linesPerThread = grayBmp.Height / threadsNum;
            int remainingLines = grayBmp.Height % threadsNum;

            Bitmap[] threadBitmaps = new Bitmap[threadsNum];
            Bitmap[] resultThreadBitmaps = new Bitmap[threadsNum];
            BitmapData[] threadBitmapDatas = new BitmapData[threadsNum];
            BitmapData[] resultThreadBitmapDatas = new BitmapData[threadsNum];
            if (threadsNum > 1)
            {
                for (int i = 0; i < threadsNum; i++)
                {
                    int startLine = i * linesPerThread + Math.Min(i, remainingLines);
                    int lineCount = linesPerThread + (i < remainingLines ? 1 : 0);

                    Rectangle rect;
                    if (i == 0)
                    {
                        rect = new Rectangle(0, startLine, grayBmp.Width, lineCount + 1);
                    }
                    else if (i == threadsNum - 1)
                    {
                        rect = new Rectangle(0, startLine - 1, grayBmp.Width, lineCount + 1);
                    }
                    else
                    {
                        rect = new Rectangle(0, startLine - 1, grayBmp.Width, lineCount + 2);
                    }
                    threadBitmaps[i] = grayBmp.Clone(rect, grayBmp.PixelFormat);
                    resultThreadBitmaps[i] = grayBmp.Clone(rect, grayBmp.PixelFormat);

                    threadBitmapDatas[i] = threadBitmaps[i].LockBits(new Rectangle(0, 0, threadBitmaps[i].Width, threadBitmaps[i].Height),
                                                               ImageLockMode.ReadWrite, threadBitmaps[i].PixelFormat);
                    resultThreadBitmapDatas[i] = resultThreadBitmaps[i].LockBits(new Rectangle(0, 0, resultThreadBitmaps[i].Width, resultThreadBitmaps[i].Height),
                                                                           ImageLockMode.ReadWrite, resultThreadBitmaps[i].PixelFormat);
                }
            }
            else
            {
                Rectangle rect = new Rectangle(0, 0, grayBmp.Width, grayBmp.Height);
                threadBitmaps[0] = grayBmp.Clone(rect, grayBmp.PixelFormat);
                resultThreadBitmaps[0] = grayBmp.Clone(rect, grayBmp.PixelFormat);
                threadBitmapDatas[0] = threadBitmaps[0].LockBits(new Rectangle(0, 0, threadBitmaps[0].Width, threadBitmaps[0].Height),
                                                               ImageLockMode.ReadWrite, threadBitmaps[0].PixelFormat);
                resultThreadBitmapDatas[0] = resultThreadBitmaps[0].LockBits(new Rectangle(0, 0, resultThreadBitmaps[0].Width, resultThreadBitmaps[0].Height),
                                                                       ImageLockMode.ReadWrite, resultThreadBitmaps[0].PixelFormat);
            }

            Stopwatch sw = Stopwatch.StartNew();
            Parallel.For(0, threadsNum, i =>
            {
                try
                {
                    IntPtr pixelDataPtr = threadBitmapDatas[i].Scan0;
                    IntPtr pixelResultDataPtr = resultThreadBitmapDatas[i].Scan0;

                    sobelDelegate(pixelDataPtr, pixelResultDataPtr, threadBitmaps[i].Width, threadBitmaps[i].Height, threadBitmapDatas[i].Stride);
                }
                finally
                {
                    threadBitmaps[i].UnlockBits(threadBitmapDatas[i]);
                    resultThreadBitmaps[i].UnlockBits(resultThreadBitmapDatas[i]);
                }
            });
            sw.Stop();

            Bitmap resultBmp = new Bitmap(grayBmp);
            using (Graphics g = Graphics.FromImage(resultBmp))
            {
                int currentLine = 0;
                for (int i = 0; i < resultThreadBitmaps.Length; ++i)
                {
                    int width = resultThreadBitmaps[i].Width;
                    int height = resultThreadBitmaps[i].Height;

                    if (i == 0)
                    {
                        g.DrawImage(resultThreadBitmaps[i], new Rectangle(0, currentLine, width, height - 1), 0, 0, width, height - 1, GraphicsUnit.Pixel);
                        currentLine += height - 1;
                    }
                    else if (i == resultThreadBitmaps.Length - 1)
                    {
                        g.DrawImage(resultThreadBitmaps[i], new Rectangle(0, currentLine, width, height - 1), 0, 1, width, height - 1, GraphicsUnit.Pixel);
                        currentLine += height - 1;
                    }
                    else
                    {
                        g.DrawImage(resultThreadBitmaps[i], new Rectangle(0, currentLine, width, height - 2), 0, 1, width, height - 2, GraphicsUnit.Pixel);
                        currentLine += height - 2;
                    }

                    resultThreadBitmaps[i].Dispose();
                }
            }

            saveMeasurementToJson(functionName, sw.ElapsedMilliseconds, threadsNum, Path.GetFileNameWithoutExtension(selectedImagePath));

            string folderPath = Path.GetFullPath(Path.Combine(appPath, @"..\..\..\..\result_imgs"));
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            string outputPath = CppBoxCheck
                ? Path.Combine(folderPath, "result_PicCpp.bmp")
                : Path.Combine(folderPath, "result_PicAsm.bmp");

            resultBmp.Save(outputPath, ImageFormat.Bmp);
            pictureBox2.Image = resultBmp;
        }


        private void saveMeasurementToJson(string functionName, long executionTime, int threadCount, string inputBmpName)
        {
            string folderPath = Path.GetFullPath(Path.Combine(appPath, @"..\..\..\..\results"));
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
            string filePath = Path.Combine(folderPath, $"results_{inputBmpName}.json");

            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);
                jsonData = JsonSerializer.Deserialize<List<Measurement>>(existingJson) ?? new List<Measurement>();
            }
            else
            {
                jsonData = new List<Measurement>();
            }

            jsonData.Add(new Measurement()
            {
                functionName = functionName,
                executionTimeMs = executionTime,
                threadCount = threadCount
            });

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(jsonData, options);

            File.WriteAllText(filePath, json);
        }
        private Bitmap convertTo8BitGrayscale(Bitmap inputBmp)
        {
            if (inputBmp.PixelFormat != PixelFormat.Format24bppRgb)
            {
                throw new ArgumentException("Bitmap must be in 24-bit format (RGB/BGR)");
            }

            Bitmap grayscaleBmp = new Bitmap(inputBmp.Width, inputBmp.Height, PixelFormat.Format8bppIndexed);

            ColorPalette palette = grayscaleBmp.Palette;
            for (int i = 0; i < 256; i++)
            {
                palette.Entries[i] = Color.FromArgb(i, i, i); // Grayscale from 0 (black) to 255 (white)
            }
            grayscaleBmp.Palette = palette;

            BitmapData inputData = inputBmp.LockBits(new Rectangle(0, 0, inputBmp.Width, inputBmp.Height),
                                                      ImageLockMode.ReadOnly, inputBmp.PixelFormat);
            BitmapData outputData = grayscaleBmp.LockBits(new Rectangle(0, 0, inputBmp.Width, inputBmp.Height),
                                                          ImageLockMode.WriteOnly, grayscaleBmp.PixelFormat);

            IntPtr inputPtr = inputData.Scan0;
            IntPtr outputPtr = outputData.Scan0;

            int inputStride = inputData.Stride;
            int outputStride = outputData.Stride;

            // Process each row
            unsafe
            {
                byte* inputRow = (byte*)inputPtr;
                byte* outputRow = (byte*)outputPtr;

                for (int y = 0; y < inputBmp.Height; y++)
                {
                    for (int x = 0; x < inputBmp.Width; x++)
                    {
                        int blue = inputRow[x * 3 + 0];
                        int green = inputRow[x * 3 + 1];
                        int red = inputRow[x * 3 + 2];
                        
                        byte gray = (byte)(0.3 * red + 0.59 * green + 0.11 * blue);

                        outputRow[x] = gray;
                    }

                    inputRow += inputStride;
                    outputRow += outputStride;
                }
            }

            inputBmp.UnlockBits(inputData);
            grayscaleBmp.UnlockBits(outputData);

            return grayscaleBmp;
        }
        private void RunButtonClick(object sender, EventArgs e)
        {
            if (!Int32.TryParse(comboBox1.Text, out int threadCount))
            {
                MessageBox.Show("Wprowadź poprawną liczbę wątków (liczba całkowita).", "Błąd formatu");
                return;
            }

            if (threadCount <= 0)
            {
                MessageBox.Show("Liczba wątków musi być większa od 0.");
                return;
            }

            if(!CppBox.Checked && !AsemblerBox.Checked)
            {
                MessageBox.Show("Zaznacz język do wykonania programu.");
                return;
            }

            try
            {
                RunButton.Enabled = false;
                runSobel(CppBox.Checked, AsemblerBox.Checked, threadCount);
                RunButton.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas wykonywania algorytmu: {ex.Message}");
            }
        }
        private void CppBoxChanged(object sender, EventArgs e)
        {
            if (CppBox.Checked)
            {
                AsemblerBox.Checked = false;
            }
        }

        private void AsemblerBoxChanged(object sender, EventArgs e)
        {
            if (AsemblerBox.Checked)
            {
                CppBox.Checked = false;
            }
        }

        private void graphButton_Click(object sender, EventArgs e)
        {
            string selectedJsonPath = "";
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "JSON Files (*.json)|*.json";
                openFileDialog.Title = "Select JSON file";
                openFileDialog.InitialDirectory = Path.GetFullPath(Path.Combine(appPath, @"..\..\..\..\results"));
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedJsonPath = openFileDialog.FileName;
                    ChartForm chartForm = new ChartForm(selectedJsonPath);
                    chartForm.ShowDialog();
                }
            }

        }
        public class Measurement
        {
            public string functionName { get; set; }
            public long executionTimeMs { get; set; }
            public int threadCount { get; set; }
        }

        private void chooseButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Bitmap Files (*.bmp)|*.bmp";
                openFileDialog.Title = "Select bmp file";
                openFileDialog.InitialDirectory = Path.GetFullPath(Path.Combine(appPath, @"..\..\..\..\")); ;
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = openFileDialog.FileName;
                }
            }
            try
            {
                pictureBox1.Image = convertTo8BitGrayscale(new Bitmap(selectedImagePath));
            }
            catch
            {
                MessageBox.Show("Wybierz plik w formacie .bmp!");
            }
        }
    }
}
