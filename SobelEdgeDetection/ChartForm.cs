using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SobelEdgeDetection
{
    public partial class ChartForm : Form
    {
        private string filePath;
        public ChartForm(string fP)
        {
            filePath = fP;
            InitializeComponent();
            LoadDataAndDisplayChart();
        }

        private void LoadDataAndDisplayChart()
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Plik nie istnieje.");
                return;
            }

            try
            {
                var jsonData = File.ReadAllText(filePath);
                var results = JsonSerializer.Deserialize<List<ResultData>>(jsonData);

                var avgTimes = results
                    .GroupBy(r => new { r.functionName, r.threadCount })
                    .Select(g => new
                    {
                        FunctionName = g.Key.functionName,
                        ThreadCount = g.Key.threadCount,
                        AvgExecutionTime = g.Average(r => r.executionTimeMs)
                    })
                    .OrderBy(data => data.ThreadCount)
                    .ToList();

                foreach (var data in avgTimes)
                {
                    if (data.FunctionName == "Cpp")
                    {
                        chart1.Series["Series1"].Points.AddXY(data.ThreadCount, data.AvgExecutionTime);
                    }
                    else if (data.FunctionName == "Asembler")
                    {
                        chart1.Series["Series2"].Points.AddXY(data.ThreadCount, data.AvgExecutionTime);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Wystąpił błąd podczas ładowania danych: " + ex.Message);
            }
        }


        private class ResultData
        {
            public string functionName { get; set; }
            public int executionTimeMs { get; set; }
            public int threadCount { get; set; }
        }
    }
}
