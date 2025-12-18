using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml;

namespace SortingVisualizerApp
{
    public partial class MainForm : Form
    {
        private DataGridView dataGridView;
        private Panel visualizationPanel;
        private MenuStrip menuStrip;
        private List<CheckBox> algorithmCheckboxes = new List<CheckBox>();
        private List<AlgorithmVisualizer> visualizers = new List<AlgorithmVisualizer>();
        private List<Label> timeLabels = new List<Label>();
        private Button generateButton;
        private ComboBox sortDirectionCombo;

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void InitializeComponent()
        {
            this.Text = "Visual Sorting Algorithms";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            var dataMenu = new ToolStripMenuItem("Данные");
            var runMenu = new ToolStripMenuItem("Сортировка");

            fileMenu.DropDownItems.Add("Загрузить из Excel", null, LoadFromExcel);
            dataMenu.DropDownItems.Add("Сгенерировать данные", null, ShowDataGenerator);

            runMenu.DropDownItems.Add("Запустить", null, RunAlgorithms);
            runMenu.DropDownItems.Add("Очистить", null, ClearAll);

            menuStrip.Items.AddRange(new[] { fileMenu, dataMenu, runMenu });
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // DataGridView
            dataGridView = new DataGridView
            {
                Location = new Point(10, 30),
                Size = new Size(300, 300),
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = false,
                ColumnCount = 1,
                ColumnHeadersVisible = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dataGridView.Columns[0].Name = "Value";
            dataGridView.DefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);
            dataGridView.DefaultCellStyle.ForeColor = Color.White;
            this.Controls.Add(dataGridView);

            // Generate button
            generateButton = new Button
            {
                Text = "Сгенерировать",
                Location = new Point(10, 340),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White
            };
            generateButton.Click += ShowDataGenerator;
            this.Controls.Add(generateButton);

            // Direction combo box
            sortDirectionCombo = new ComboBox
            {
                Location = new Point(120, 340),
                Size = new Size(100, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Items = { "По возрастанию", "По убыванию" },
                SelectedIndex = 0,
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White
            };
            this.Controls.Add(sortDirectionCombo);

            // Checkboxes for algorithms
            string[] algos = { "Bubble Sort", "Insertion Sort", "Cocktail Sort", "Quick Sort", "Bogo Sort" };
            for (int i = 0; i < algos.Length; i++)
            {
                var cb = new CheckBox
                {
                    Text = algos[i],
                    Location = new Point(10, 380 + i * 25),
                    Size = new Size(150, 20),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent
                };
                this.Controls.Add(cb);
                algorithmCheckboxes.Add(cb);
            }

            // Visualization panel
            visualizationPanel = new Panel
            {
                Location = new Point(330, 30),
                Size = new Size(this.Width - 350, this.Height - 100),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.Black
            };
            this.Controls.Add(visualizationPanel);
        }

        private void LoadFromExcel(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx|All Files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    using (var package = new ExcelPackage(new FileInfo(openFileDialog.FileName)))
                    {
                        var ws = package.Workbook.Worksheets[0];
                        int col = ws.Dimension.End.Column;
                        int row = ws.Dimension.End.Row;

                        dataGridView.Rows.Clear();
                        for (int r = 1; r <= row; r++)
                        {
                            var cellValue = ws.Cells[r, 1].Value?.ToString();
                            if (double.TryParse(cellValue, out _))
                            {
                                dataGridView.Rows.Add(cellValue);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки Excel: " + ex.Message);
                }
            }
        }

        private void ShowDataGenerator(object sender, EventArgs e)
        {
            DataGenerator dg = new DataGenerator();
            if (dg.ShowDialog() == DialogResult.OK)
            {
                dataGridView.Rows.Clear();
                foreach (var val in dg.GeneratedData)
                {
                    dataGridView.Rows.Add(val.ToString());
                }
            }
        }

        private void RunAlgorithms(object sender, EventArgs e)
        {
            var inputValues = new List<int>();
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Cells[0].Value != null && int.TryParse(row.Cells[0].Value.ToString(), out int value))
                {
                    inputValues.Add(value);
                }
            }

            if (inputValues.Count == 0)
            {
                MessageBox.Show("Нет данных для сортировки.");
                return;
            }

            bool ascending = sortDirectionCombo.SelectedIndex == 0;

            visualizationPanel.Controls.Clear();
            visualizers.Clear();
            timeLabels.Clear();

            int count = algorithmCheckboxes.Count(c => c.Checked);
            if (count == 0)
            {
                MessageBox.Show("Выберите хотя бы один алгоритм.");
                return;
            }

            int cols = (int)Math.Ceiling(Math.Sqrt(count));
            int rows = (int)Math.Ceiling((double)count / cols);
            int w = visualizationPanel.Width / cols;
            int h = (visualizationPanel.Height - 50) / rows;

            int index = 0;
            for (int i = 0; i < algorithmCheckboxes.Count; i++)
            {
                if (!algorithmCheckboxes[i].Checked) continue;

                var av = new AlgorithmVisualizer
                {
                    Location = new Point((index % cols) * w, (index / cols) * h),
                    Size = new Size(w, h - 20),
                    ArrayToSort = inputValues.ToArray(),
                    AlgorithmType = i,
                    Ascending = ascending
                };
                visualizationPanel.Controls.Add(av);

                var lbl = new Label
                {
                    Text = $"{algorithmCheckboxes[i].Text}: -- ms",
                    Location = new Point((index % cols) * w, (index / cols) * h + h - 20),
                    Size = new Size(w, 20),
                    ForeColor = Color.White
                };
                visualizationPanel.Controls.Add(lbl);
                timeLabels.Add(lbl);

                visualizers.Add(av);
                index++;
            }

            Task.Run(() =>
            {
                foreach (var viz in visualizers)
                {
                    viz.StartSorting(timeLabels[visualizers.IndexOf(viz)]);
                }
            });
        }

        private void ClearAll(object sender, EventArgs e)
        {
            dataGridView.Rows.Clear();
            visualizationPanel.Controls.Clear();
            visualizers.Clear();
            timeLabels.Clear();
        }
    }
}