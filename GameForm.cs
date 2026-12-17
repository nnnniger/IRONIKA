
using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using Microsoft.VisualBasic;

namespace IRONIKA_0_2
{
    public partial class GameForm : Form
    {
        //------------------------------------------------------------------------------------
        // Переменные игровой логики
        //------------------------------------------------------------------------------------

        private string[,] currentMatrix = new string[0, 0];

        private List<string> wordsToFind = new List<string>();

        private HashSet<string> foundWords =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private int selectedStartRow = -1;
        private int selectedStartColumn = -1;

        private bool levelCompleted = false;


        //------------------------------------------------------------------------------------
        // Переменные игрового таймера
        //------------------------------------------------------------------------------------

        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();

        private int elapsedSeconds = 0;

        private bool returnToMenu = false;


        //------------------------------------------------------------------------------------
        // Конструктор игрового окна
        //------------------------------------------------------------------------------------

        public GameForm()
        {
            InitializeComponent();

            // Настройка таймера
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;

            BuildGrid();
            LoadWords();

            lblLevelTitle.Text = $"УРОВЕНЬ {GameSettings.CURRENT_LEVEL}";

            dgvGrid.SizeChanged += DgvGrid_SizeChanged;
            dgvGrid.CellClick += DgvGrid_CellClick;

            this.FormClosing += GameForm_FormClosing;
            this.Shown += GameForm_Shown;
        }


        //------------------------------------------------------------------------------------
        // События игрового окна
        //------------------------------------------------------------------------------------

        private void GameForm_Shown(object sender, EventArgs e)
        {
            FitGridToControl();

            dgvGrid.ClearSelection();
            dgvGrid.CurrentCell = null;

            gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;

            int minutes = elapsedSeconds / 60;
            int seconds = elapsedSeconds % 60;

            lblTimer.Text = $"{minutes:D2}:{seconds:D2}";
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            gameTimer.Stop();

            if (!returnToMenu)
                Application.Exit();
        }


        //------------------------------------------------------------------------------------
        // Получение размера игрового поля
        //------------------------------------------------------------------------------------

        private int GetGridSize()
        {
            switch (GameSettings.CURRENT_LEVEL)
            {
                case 1:
                    return 5;

                case 2:
                    return 7;

                case 3:
                    return 8;

                default:
                    return 5;
            }
        }


        //------------------------------------------------------------------------------------
        // Загрузка матрицы из TXT-файла
        //------------------------------------------------------------------------------------

        private string[,] LoadMatrix()
        {
            int gridSize = GetGridSize();

            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            string matrixPath = Path.Combine(
                basePath,
                $"Files/Levels/Level{GameSettings.CURRENT_LEVEL}/Matrix.txt"
            );

            string[] lines = File.ReadAllLines(matrixPath);

            string[,] matrix = new string[gridSize, gridSize];

            for (int row = 0; row < gridSize; row++)
            {
                string[] letters = lines[row].Split(
                    new char[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                for (int column = 0; column < gridSize; column++)
                {
                    matrix[row, column] = letters[column];
                }
            }

            return matrix;
        }


        //------------------------------------------------------------------------------------
        // Загрузка слов из TXT-файла
        //------------------------------------------------------------------------------------

        private void LoadWords()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            string wordsPath = Path.Combine(
                basePath,
                $"Files/Levels/Level{GameSettings.CURRENT_LEVEL}/Words.txt"
            );

            string[] words = File.ReadAllLines(wordsPath);

            lstWords.Items.Clear();
            wordsToFind.Clear();
            foundWords.Clear();

            foreach (string word in words)
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    string cleanWord = word.Trim();

                    wordsToFind.Add(cleanWord);
                    lstWords.Items.Add(cleanWord);
                }
            }
        }


        //------------------------------------------------------------------------------------
        // Создание игрового поля
        //------------------------------------------------------------------------------------

        private void BuildGrid()
        {
            int gridSize = GetGridSize();

            currentMatrix = LoadMatrix();

            dgvGrid.Rows.Clear();
            dgvGrid.Columns.Clear();

            // Настройки таблицы
            dgvGrid.ColumnHeadersVisible = false;
            dgvGrid.RowHeadersVisible = false;

            dgvGrid.ScrollBars = ScrollBars.None;
            dgvGrid.BorderStyle = BorderStyle.None;

            dgvGrid.AllowUserToAddRows = false;
            dgvGrid.AllowUserToDeleteRows = false;
            dgvGrid.AllowUserToResizeColumns = false;
            dgvGrid.AllowUserToResizeRows = false;

            dgvGrid.ReadOnly = true;
            dgvGrid.MultiSelect = false;

            dgvGrid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvGrid.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            // Создание столбцов
            for (int i = 0; i < gridSize; i++)
            {
                DataGridViewTextBoxColumn column =
                    new DataGridViewTextBoxColumn();

                column.SortMode =
                    DataGridViewColumnSortMode.NotSortable;

                dgvGrid.Columns.Add(column);
            }

            // Создание строк
            for (int i = 0; i < gridSize; i++)
            {
                dgvGrid.Rows.Add();
            }

            // Заполнение таблицы
            for (int row = 0; row < gridSize; row++)
            {
                for (int column = 0; column < gridSize; column++)
                {
                    dgvGrid.Rows[row].Cells[column].Value =
                        currentMatrix[row, column];
                }
            }

            FitGridToControl();
        }


        //------------------------------------------------------------------------------------
        // Обработка нажатий на ячейки
        //------------------------------------------------------------------------------------

        private void DgvGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (levelCompleted)
                return;

            // Игнорируем заголовки таблицы
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // Первое нажатие
            if (selectedStartRow == -1)
            {
                selectedStartRow = e.RowIndex;
                selectedStartColumn = e.ColumnIndex;

                dgvGrid.CurrentCell = null;
                dgvGrid.ClearSelection();

                dgvGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = true;

                RestoreGridPosition();

                return;
            }

            // Второе нажатие
            int endRow = e.RowIndex;
            int endColumn = e.ColumnIndex;

            CheckSelectedWord(endRow, endColumn);
        }


        //------------------------------------------------------------------------------------
        // Проверка выбранного слова
        //------------------------------------------------------------------------------------

        private void CheckSelectedWord(int endRow, int endColumn)
        {
            bool isHorizontal = selectedStartRow == endRow;
            bool isVertical = selectedStartColumn == endColumn;

            if (!isHorizontal && !isVertical)
            {
                ResetSelection();
                return;
            }

            // Вычисляем направление движения
            int rowStep = Math.Sign(endRow - selectedStartRow);
            int columnStep = Math.Sign(endColumn - selectedStartColumn);

            int wordLength = Math.Abs(
                (endRow - selectedStartRow) +
                (endColumn - selectedStartColumn)
            ) + 1;

            // Собираем выбранные буквы
            string selectedWord = "";

            for (int i = 0; i < wordLength; i++)
            {
                int row = selectedStartRow + i * rowStep;
                int column = selectedStartColumn + i * columnStep;

                selectedWord += currentMatrix[row, column];
            }

            // Проверяем слово
            int foundIndex = -1;

            for (int i = 0; i < wordsToFind.Count; i++)
            {
                string targetWord = wordsToFind[i];

                if (foundWords.Contains(targetWord))
                    continue;

                string reversedWord = ReverseWord(targetWord);

                if (string.Equals(
                    selectedWord,
                    targetWord,
                    StringComparison.OrdinalIgnoreCase
                ) ||
                string.Equals(
                    selectedWord,
                    reversedWord,
                    StringComparison.OrdinalIgnoreCase
                ))
                {
                    foundIndex = i;
                    break;
                }
            }

            // Если слово найдено
            if (foundIndex != -1)
            {
                MarkFoundWord(
                    foundIndex,
                    wordLength,
                    rowStep,
                    columnStep
                );
            }

            ResetSelection();
        }


        //------------------------------------------------------------------------------------
        // Переворот слова
        //------------------------------------------------------------------------------------

        private string ReverseWord(string word)
        {
            char[] letters = word.ToCharArray();

            Array.Reverse(letters);

            return new string(letters);
        }


        //------------------------------------------------------------------------------------
        // Отметка найденного слова
        //------------------------------------------------------------------------------------

        private void MarkFoundWord(
            int wordIndex,
            int wordLength,
            int rowStep,
            int columnStep)
        {
            string word = wordsToFind[wordIndex];

            foundWords.Add(word);

            // Зачёркиваем найденное слово
            lstWords.Items[wordIndex] = "✓ " + word;

            // Подсвечиваем найденные буквы
            for (int i = 0; i < wordLength; i++)
            {
                int row = selectedStartRow + i * rowStep;
                int column = selectedStartColumn + i * columnStep;

                DataGridViewCell cell =
                    dgvGrid.Rows[row].Cells[column];

                cell.Style.BackColor = Color.LightGreen;
                cell.Style.SelectionBackColor = Color.LightGreen;
            }

            // Проверяем завершение уровня
            if (foundWords.Count == wordsToFind.Count)
            {
                CompleteLevel();
            }
        }


        //------------------------------------------------------------------------------------
        // Завершение уровня
        //------------------------------------------------------------------------------------

        private void CompleteLevel()
        {
            levelCompleted = true;

            // Останавливаем таймер, не обнуляя накопленное время
            gameTimer.Stop();

            if (GameSettings.CURRENT_LEVEL < 3)
            {
                MessageBox.Show(
                    $"Поздравляем!\n\nВсе слова уровня {GameSettings.CURRENT_LEVEL} найдены!\n\nНажмите ОК, чтобы перейти дальше.",
                    "IRONIKA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Переходим к следующему уровню
                GameSettings.CURRENT_LEVEL++;

                LoadWords();
                BuildGrid();

                // Сбрасываем состояние текущего уровня
                selectedStartRow = -1;
                selectedStartColumn = -1;
                levelCompleted = false;

                lblLevelTitle.Text =
                    $"УРОВЕНЬ {GameSettings.CURRENT_LEVEL}";

                dgvGrid.ClearSelection();
                dgvGrid.CurrentCell = null;

                FitGridToControl();

                // Продолжаем общий таймер
                gameTimer.Start();
            }
            else
            {
                gameTimer.Stop();

                string playerName = SaveResult();

                using (VictoryForm victoryForm = new VictoryForm(playerName, elapsedSeconds))
                {
                    DialogResult result = victoryForm.ShowDialog(this);

                    if (result == DialogResult.OK)
                    {
                        foreach (Form form in Application.OpenForms)
                        {
                            if (form is IRONIKA menuForm)
                            {
                                menuForm.Show();
                                menuForm.Activate();
                                break;
                            }
                        }

                        returnToMenu = true;
                        Close();
                    }
                }
            }
        }


        //------------------------------------------------------------------------------------
        // Сохранение результата игрока
        //------------------------------------------------------------------------------------

        private string SaveResult()
        {
            string playerName = Interaction.InputBox(
                "Введите своё имя для таблицы лидеров:",
                "IRONIKA — НОВЫЙ РЕКОРД",
                "Игрок"
            );

            // Если имя не введено, используем стандартное
            if (string.IsNullOrWhiteSpace(playerName))
            {
                playerName = "Игрок";
            }

            // Убираем символы-разделители
            playerName = playerName.Trim()
                .Replace(";", " ")
                .Replace("\r", "")
                .Replace("\n", "");

            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            string folderPath = Path.Combine(
                basePath,
                "Files/LiderTab"
            );

            // Создаём папку, если её ещё нет
            Directory.CreateDirectory(folderPath);

            string resultsPath = Path.Combine(
                folderPath,
                "Results.txt"
            );

            // Записываем имя и время в секундах
            string result = $"{playerName};{elapsedSeconds}";

            File.AppendAllText(
                resultsPath,
                result + Environment.NewLine
            );

            return playerName;
        }


        //------------------------------------------------------------------------------------
        // Сброс выбора ячеек
        //------------------------------------------------------------------------------------

        private void ResetSelection()
        {
            selectedStartRow = -1;
            selectedStartColumn = -1;

            dgvGrid.ClearSelection();
            dgvGrid.CurrentCell = null;

            RestoreGridPosition();
        }


        //------------------------------------------------------------------------------------
        // Возвращение таблицы к первой строке
        //------------------------------------------------------------------------------------

        private void RestoreGridPosition()
        {
            if (dgvGrid.Rows.Count == 0 || !dgvGrid.IsHandleCreated)
                return;

            dgvGrid.BeginInvoke((MethodInvoker)delegate
            {
                if (dgvGrid.Rows.Count > 0)
                {
                    dgvGrid.FirstDisplayedScrollingRowIndex = 0;
                }
            });
        }


        //------------------------------------------------------------------------------------
        // Подгонка ячеек под размер игрового поля
        //------------------------------------------------------------------------------------

        private void FitGridToControl()
        {
            int gridSize = GetGridSize();

            if (dgvGrid.ClientSize.Width <= 0 ||
                dgvGrid.ClientSize.Height <= 0)
            {
                return;
            }

            int cellWidth =
                dgvGrid.ClientSize.Width / gridSize;

            int cellHeight =
                dgvGrid.ClientSize.Height / gridSize;

            int extraWidth =
                dgvGrid.ClientSize.Width % gridSize;

            int extraHeight =
                dgvGrid.ClientSize.Height % gridSize;

            for (int i = 0; i < gridSize; i++)
            {
                dgvGrid.Columns[i].Width =
                    cellWidth + (i < extraWidth ? 1 : 0);

                dgvGrid.Rows[i].Height =
                    cellHeight + (i < extraHeight ? 1 : 0);
            }
        }


        //------------------------------------------------------------------------------------
        // Изменение размеров игрового поля
        //------------------------------------------------------------------------------------

        private void DgvGrid_SizeChanged(object sender, EventArgs e)
        {
            FitGridToControl();
        }
    }
}
