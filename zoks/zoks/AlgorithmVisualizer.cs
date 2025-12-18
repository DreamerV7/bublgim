using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SortingVisualizerApp
{
    public partial class AlgorithmVisualizer : UserControl
    {
        public int[] ArrayToSort { get; set; }
        public int AlgorithmType { get; set; } // 0-4
        public bool Ascending { get; set; }

        // Добавляем свойство для отображения значений
        public bool ShowValues { get; set; } = true;
        public string SortedArrayText { get; private set; } = "";

        private System.Windows.Forms.Timer updateTimer = new System.Windows.Forms.Timer();
        private Graphics g;
        private Pen pen = new Pen(Color.LightBlue, 1);
        private SolidBrush brush = new SolidBrush(Color.White);
        private Font valueFont = new Font("Arial", 8);
        private SolidBrush textBrush = new SolidBrush(Color.Black);

        public AlgorithmVisualizer()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            updateTimer.Interval = 100;
            updateTimer.Tick += UpdateTimer_Tick;
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            g = e.Graphics;
            g.Clear(Color.Black);

            if (ArrayToSort != null && ArrayToSort.Length > 0)
            {
                float barWidth = (float)this.Width / ArrayToSort.Length;
                int maxVal = ArrayToSort.Max();
                int minVal = ArrayToSort.Min();

                // Определяем диапазон для отображения
                float range = Math.Max(Math.Abs(maxVal), Math.Abs(minVal));
                if (range == 0) range = 1;

                for (int i = 0; i < ArrayToSort.Length; i++)
                {
                    // Определяем цвет столбца
                    SolidBrush currentBrush;

                    // Проверяем, отсортирован ли массив полностью
                    bool isSorted = IsArraySorted();

                    if (isSorted)
                    {
                        // Зеленый цвет для отсортированного массива
                        currentBrush = new SolidBrush(Color.LimeGreen);
                    }
                    else
                    {
                        // Белый цвет для несортированного
                        currentBrush = new SolidBrush(Color.White);
                    }

                    // Высота столбца (нормализованная)
                    float normalizedValue = (float)(ArrayToSort[i] - minVal) / (maxVal - minVal);
                    if (maxVal == minVal) normalizedValue = 0.5f;

                    float height = normalizedValue * (this.Height - 20); // Оставляем место для текста

                    float x = i * barWidth;
                    float y = this.Height - height - 20; // Смещаем вверх для текста

                    g.FillRectangle(currentBrush, x, y, barWidth, height);

                    // Рисуем рамку
                    g.DrawRectangle(Pens.DarkGray, x, y, barWidth, height);

                    // Отображаем значение над столбцом
                    if (ShowValues && barWidth > 15) // Показываем значения только если столбцы достаточно широкие
                    {
                        string valueText = ArrayToSort[i].ToString();
                        SizeF textSize = g.MeasureString(valueText, valueFont);

                        // Центрируем текст над столбцом
                        float textX = x + (barWidth - textSize.Width) / 2;
                        float textY = y - textSize.Height - 2;

                        // Рисуем фон для текста для лучшей читаемости
                        g.FillRectangle(Brushes.Black, textX, textY, textSize.Width, textSize.Height);
                        g.DrawString(valueText, valueFont, Brushes.White, textX, textY);
                    }

                    currentBrush.Dispose();
                }

                // Отображаем информацию об отсортированном массиве внизу
                string sortedInfo = IsArraySorted() ? "Массив отсортирован" : "Массив не отсортирован";
                g.DrawString(sortedInfo, new Font("Arial", 10, FontStyle.Bold),
                           IsArraySorted() ? Brushes.LimeGreen : Brushes.White,
                           5, this.Height - 18);

                // Если массив отсортирован, показываем его в виде строки
                if (IsArraySorted() && !string.IsNullOrEmpty(SortedArrayText))
                {
                    SizeF textSize = g.MeasureString(SortedArrayText, valueFont);
                    g.DrawString(SortedArrayText, valueFont, Brushes.Yellow,
                               (this.Width - textSize.Width) / 2, 5);
                }
            }
        }

        public async void StartSorting(Label timeLabel)
        {
            int[] arr = (int[])ArrayToSort.Clone();
            var sw = System.Diagnostics.Stopwatch.StartNew();

            await Task.Run(() =>
            {
                switch (AlgorithmType)
                {
                    case 0: BubbleSort(arr, UpdateUI); break;
                    case 1: InsertionSort(arr, UpdateUI); break;
                    case 2: CocktailSort(arr, UpdateUI); break;
                    case 3: QuickSort(arr, 0, arr.Length - 1, UpdateUI); break;
                    case 4: BogoSort(arr, UpdateUI); break;
                }
            });

            sw.Stop();

            // Сохраняем отсортированный массив
            ArrayToSort = arr;

            // Генерируем текстовое представление отсортированного массива
            SortedArrayText = "Отсортированный массив: " + string.Join(", ", ArrayToSort);

            // Обновляем отображение
            this.Invoke((MethodInvoker)(() =>
            {
                this.Invalidate(); // Перерисовываем контрол

                // Показываем предупреждение для BogoSort с большими массивами
                if (AlgorithmType == 4 && ArrayToSort.Length > 8)
                {
                    timeLabel.Text = $"{GetAlgorithmName()} (сокращенный): {sw.ElapsedMilliseconds} ms";
                    timeLabel.ForeColor = Color.Orange;
                }
                else
                {
                    timeLabel.Text = $"{GetAlgorithmName()}: {sw.ElapsedMilliseconds} ms";
                    timeLabel.ForeColor = Color.Black;
                }
            }));
        }

        // Метод для получения отсортированного массива в виде строки
        public string GetSortedArrayAsString()
        {
            if (ArrayToSort == null || ArrayToSort.Length == 0)
                return "Массив пуст";

            return string.Join(", ", ArrayToSort);
        }

        // Метод для получения подробного отчета
        public string GetSortingReport()
        {
            if (ArrayToSort == null || ArrayToSort.Length == 0)
                return "Нет данных";

            string report = $@"Алгоритм сортировки: {GetAlgorithmName()}
Направление: {(Ascending ? "По возрастанию" : "По убыванию")}
Размер массива: {ArrayToSort.Length}
Отсортирован: {(IsArraySorted() ? "Да" : "Нет")}
Отсортированный массив: {string.Join(", ", ArrayToSort)}
Минимальное значение: {ArrayToSort.Min()}
Максимальное значение: {ArrayToSort.Max()}
Сумма элементов: {ArrayToSort.Sum()}
Среднее значение: {ArrayToSort.Average():F2}";

            return report;
        }

        private void UpdateUI(int[] arr)
        {
            // Клонируем массив для отображения
            ArrayToSort = (int[])arr.Clone();

            // Обновляем UI, если это необходимо
            if (this.InvokeRequired)
            {
                this.Invoke((MethodInvoker)(() =>
                {
                    this.Invalidate();
                    Application.DoEvents(); // Обрабатываем события UI
                }));
            }
            else
            {
                this.Invalidate();
                Application.DoEvents();
            }

            Thread.Sleep(50); // Задержка для визуализации
        }

        #region Алгоритмы
        private void BubbleSort(int[] arr, Action<int[]> onUpdate)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if ((Ascending && arr[j] > arr[j + 1]) || (!Ascending && arr[j] < arr[j + 1]))
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                        onUpdate(arr);
                    }
                }
            }
        }

        private void InsertionSort(int[] arr, Action<int[]> onUpdate)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && ((Ascending && arr[j] > key) || (!Ascending && arr[j] < key)))
                {
                    arr[j + 1] = arr[j];
                    j--;
                    onUpdate(arr);
                }
                arr[j + 1] = key;
                onUpdate(arr);
            }
        }

        private void CocktailSort(int[] arr, Action<int[]> onUpdate)
        {
            int start = 0;
            int end = arr.Length - 1;
            bool swapped = true;

            while (swapped)
            {
                swapped = false;
                for (int i = start; i < end; i++)
                {
                    if ((Ascending && arr[i] > arr[i + 1]) || (!Ascending && arr[i] < arr[i + 1]))
                    {
                        (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                        swapped = true;
                        onUpdate(arr);
                    }
                }
                if (!swapped) break;
                end--;

                for (int i = end - 1; i >= start; i--)
                {
                    if ((Ascending && arr[i] > arr[i + 1]) || (!Ascending && arr[i] < arr[i + 1]))
                    {
                        (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                        swapped = true;
                        onUpdate(arr);
                    }
                }
                start++;
            }
        }

        private void QuickSort(int[] arr, int low, int high, Action<int[]> onUpdate)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high, onUpdate);
                QuickSort(arr, low, pi - 1, onUpdate);
                QuickSort(arr, pi + 1, high, onUpdate);
            }
        }

        private int Partition(int[] arr, int low, int high, Action<int[]> onUpdate)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if ((Ascending && arr[j] <= pivot) || (!Ascending && arr[j] >= pivot))
                {
                    i++;
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                    onUpdate(arr);
                }
            }
            (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
            onUpdate(arr);
            return i + 1;
        }

        private void BogoSort(int[] arr, Action<int[]> onUpdate)
        {
            Random rnd = new Random();
            int attempts = 0;
            int maxAttempts = 10000; // Ограничение на количество попыток
            DateTime startTime = DateTime.Now;

            // Для массивов больше 8 элементов BogoSort будет нереалистично долгим
            if (arr.Length > 8)
            {
                // Используем улучшенную версию для больших массивов
                ImprovedBogoSort(arr, rnd, onUpdate, maxAttempts);
                return;
            }

            while (!IsSorted(arr) && attempts < maxAttempts)
            {
                attempts++;
                Shuffle(arr, rnd);
                onUpdate(arr);

                // Добавляем небольшую задержку для визуализации
                Thread.Sleep(Math.Max(100 - attempts / 10, 10));

                // Проверяем время выполнения (максимум 30 секунд)
                if ((DateTime.Now - startTime).TotalSeconds > 30)
                {
                    // Переключаемся на BubbleSort для завершения
                    this.Invoke((MethodInvoker)(() =>
                    {
                        MessageBox.Show($"BogoSort остановлен по таймауту после {attempts} попыток. Используется Bubble Sort для завершения.",
                                      "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }));

                    // Завершаем сортировку BubbleSort
                    BubbleSort(arr, onUpdate);
                    return;
                }
            }

            if (attempts >= maxAttempts && !IsSorted(arr))
            {
                this.Invoke((MethodInvoker)(() =>
                {
                    MessageBox.Show($"BogoSort достиг максимального количества попыток ({maxAttempts}). Используется Bubble Sort для завершения.",
                                  "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }));

                // Завершаем сортировку BubbleSort
                BubbleSort(arr, onUpdate);
            }
        }

        // Улучшенная версия BogoSort для больших массивов
        private void ImprovedBogoSort(int[] arr, Random rnd, Action<int[]> onUpdate, int maxAttempts)
        {
            int attempts = 0;
            DateTime startTime = DateTime.Now;

            // Сначала пытаемся отсортировать "умным" способом
            while (!IsSorted(arr) && attempts < maxAttempts / 2)
            {
                attempts++;

                // Умное перемешивание - меняем местами только элементы, которые не на своих местах
                SmartShuffle(arr, rnd);
                onUpdate(arr);

                Thread.Sleep(Math.Max(50 - attempts / 20, 10));

                // Проверяем время выполнения
                if ((DateTime.Now - startTime).TotalSeconds > 20)
                    break;
            }

            // Если не отсортировали за половину попыток, переключаемся на BubbleSort
            if (!IsSorted(arr))
            {
                this.Invoke((MethodInvoker)(() =>
                {
                    MessageBox.Show($"BogoSort не справился с массивом из {arr.Length} элементов. Используется Bubble Sort для завершения.",
                                  "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }));

                BubbleSort(arr, onUpdate);
            }
        }

        // Умное перемешивание - меняем местами только элементы, которые находятся не на своих местах
        private void SmartShuffle(int[] arr, Random rnd)
        {
            // Находим элементы, которые не на своих местах
            List<int> misplacedIndices = new List<int>();

            for (int i = 0; i < arr.Length; i++)
            {
                // Проверяем, находится ли элемент на правильной позиции
                bool isCorrectPosition = true;

                if (Ascending)
                {
                    // Для сортировки по возрастанию
                    for (int j = 0; j < i; j++)
                    {
                        if (arr[j] > arr[i])
                        {
                            isCorrectPosition = false;
                            break;
                        }
                    }
                    for (int j = i + 1; j < arr.Length; j++)
                    {
                        if (arr[i] > arr[j])
                        {
                            isCorrectPosition = false;
                            break;
                        }
                    }
                }
                else
                {
                    // Для сортировки по убыванию
                    for (int j = 0; j < i; j++)
                    {
                        if (arr[j] < arr[i])
                        {
                            isCorrectPosition = false;
                            break;
                        }
                    }
                    for (int j = i + 1; j < arr.Length; j++)
                    {
                        if (arr[i] < arr[j])
                        {
                            isCorrectPosition = false;
                            break;
                        }
                    }
                }

                if (!isCorrectPosition)
                    misplacedIndices.Add(i);
            }

            // Если все элементы на своих местах, ничего не делаем
            if (misplacedIndices.Count == 0)
                return;

            // Перемешиваем только элементы, которые не на своих местах
            for (int i = 0; i < Math.Min(misplacedIndices.Count, 5); i++)
            {
                int idx1 = rnd.Next(misplacedIndices.Count);
                int idx2 = rnd.Next(misplacedIndices.Count);

                if (idx1 != idx2)
                {
                    int index1 = misplacedIndices[idx1];
                    int index2 = misplacedIndices[idx2];
                    (arr[index1], arr[index2]) = (arr[index2], arr[index1]);
                }
            }
        }

        private bool IsSorted(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                if ((Ascending && arr[i - 1] > arr[i]) || (!Ascending && arr[i - 1] < arr[i]))
                    return false;
            }
            return true;
        }

        private void Shuffle(int[] arr, Random rnd)
        {
            for (int i = arr.Length - 1; i >= 1; i--)
            {
                int j = rnd.Next(i + 1);
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }
        #endregion

        private string GetAlgorithmName()
        {
            switch (AlgorithmType)
            {
                case 0:
                    return "Сортировка пузырьком";
                case 1:
                    return "Сортировка вставками";
                case 2:
                    return "Шейкерная сортировка";
                case 3:
                    return "Быстрая сортировка";
                case 4:
                    return ArrayToSort != null && ArrayToSort.Length > 8 ?
                           "Bogo Sort (сокращенный)" : "Bogo Sort";
                default:
                    return "Неизвестный алгоритм";
            }
        }

        public bool IsArraySorted()
        {
            if (ArrayToSort == null || ArrayToSort.Length <= 1)
                return true;

            for (int i = 1; i < ArrayToSort.Length; i++)
            {
                if ((Ascending && ArrayToSort[i - 1] > ArrayToSort[i]) ||
                    (!Ascending && ArrayToSort[i - 1] < ArrayToSort[i]))
                    return false;
            }
            return true;
        }
    }
}