using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace SortingVisualizerApp
{
    public partial class DataGenerator : Form
    {
        public int[] GeneratedData { get; private set; }

        private NumericUpDown numCount, minNum, maxNum;
        private ComboBox typeBox;
        private Button okBtn;

        public DataGenerator()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Генерация данных";
            this.Size = new Size(300, 200);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblCount = new Label { Text = "Количество:", Location = new Point(10, 20), Size = new Size(80, 20) };
            numCount = new NumericUpDown { Location = new Point(100, 20), Size = new Size(100, 20), Minimum = 1, Maximum = 1000, Value = 20 };

            Label lblMin = new Label { Text = "Минимум:", Location = new Point(10, 50), Size = new Size(80, 20) };
            minNum = new NumericUpDown { Location = new Point(100, 50), Size = new Size(100, 20), Minimum = -1000, Maximum = 1000, Value = 0 };

            Label lblMax = new Label { Text = "Максимум:", Location = new Point(10, 80), Size = new Size(80, 20) };
            maxNum = new NumericUpDown { Location = new Point(100, 80), Size = new Size(100, 20), Minimum = -1000, Maximum = 1000, Value = 100 };

            Label lblType = new Label { Text = "Тип:", Location = new Point(10, 110), Size = new Size(80, 20) };
            typeBox = new ComboBox { Location = new Point(100, 110), Size = new Size(100, 20) };
            typeBox.Items.AddRange(new object[] { "Случайные", "Отсортированные", "Обратно" });
            typeBox.SelectedIndex = 0;

            okBtn = new Button { Text = "ОК", Location = new Point(100, 140), Size = new Size(80, 30) };
            okBtn.Click += (_, __) => GenerateAndClose();

            this.Controls.AddRange(new Control[] { lblCount, numCount, lblMin, minNum, lblMax, maxNum, lblType, typeBox, okBtn });
        }

        private void GenerateAndClose()
        {
            int count = (int)numCount.Value;
            int min = (int)minNum.Value;
            int max = (int)maxNum.Value;

            Random rnd = new Random();
            int[] data = new int[count];

            switch (typeBox.SelectedIndex)
            {
                case 0: // Случайные
                    for (int i = 0; i < count; i++) data[i] = rnd.Next(min, max + 1);
                    break;
                case 1: // Отсортированные
                    for (int i = 0; i < count; i++) data[i] = min + i;
                    break;
                case 2: // Обратно
                    for (int i = 0; i < count; i++) data[i] = max - i;
                    break;
            }

            GeneratedData = data;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}