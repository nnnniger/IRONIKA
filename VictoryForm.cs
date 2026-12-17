using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace IRONIKA_0_2
{
    public partial class VictoryForm : Form
    {
        //------------------------------------------------------------------------------------
        // Данные финального экрана
        //------------------------------------------------------------------------------------

        private readonly System.Windows.Forms.Timer crownTimer = new System.Windows.Forms.Timer();
        private bool crownMovingUp = true;
        private int crownStartY;


        //------------------------------------------------------------------------------------
        // Конструктор финального экрана
        //------------------------------------------------------------------------------------

        public VictoryForm(string playerName, int totalSeconds)
        {
            InitializeComponent();

            lblWinnerName.Text = playerName;
            lblTotalTime.Text = FormatTime(totalSeconds);

            LoadLeaderboard();

            crownStartY = lblCrown.Top;
            crownTimer.Interval = 35;
            crownTimer.Tick += CrownTimer_Tick;
            Shown += VictoryForm_Shown;
            FormClosed += VictoryForm_FormClosed;
            FormClosing += VictoryForm_FormClosing;
        }


        //------------------------------------------------------------------------------------
        // Анимация короны
        //------------------------------------------------------------------------------------

        private void VictoryForm_Shown(object? sender, EventArgs e)
        {
            crownTimer.Start();
        }

        private void CrownTimer_Tick(object? sender, EventArgs e)
        {
            if (crownMovingUp)
            {
                lblCrown.Top -= 2;

                if (lblCrown.Top <= crownStartY - 12)
                    crownMovingUp = false;
            }
            else
            {
                lblCrown.Top += 2;

                if (lblCrown.Top >= crownStartY)
                    crownMovingUp = true;
            }
        }

        private void VictoryForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.None)
                DialogResult = DialogResult.OK;
        }

        private void VictoryForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            crownTimer.Stop();
        }


        //------------------------------------------------------------------------------------
        // Загрузка и сортировка таблицы лидеров
        //------------------------------------------------------------------------------------

        private void LoadLeaderboard()
        {
            string resultsPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Files/LiderTab/Results.txt"
            );

            List<(string Name, int Seconds)> results = new List<(string, int)>();

            if (File.Exists(resultsPath))
            {
                string[] lines = File.ReadAllLines(resultsPath);

                foreach (string line in lines)
                {
                    string[] parts = line.Split(';');

                    if (parts.Length == 2 && int.TryParse(parts[1], out int seconds))
                    {
                        results.Add((parts[0], seconds));
                    }
                }
            }

            var sortedResults = results
                .OrderBy(result => result.Seconds)
                .ToList();

            dgvLeaderboard.Rows.Clear();

            for (int i = 0; i < sortedResults.Count; i++)
            {
                dgvLeaderboard.Rows.Add(
                    i + 1,
                    sortedResults[i].Name,
                    FormatTime(sortedResults[i].Seconds)
                );
            }
        }


        //------------------------------------------------------------------------------------
        // Форматирование времени прохождения
        //------------------------------------------------------------------------------------

        private string FormatTime(int seconds)
        {
            int hours = seconds / 3600;
            int minutes = (seconds % 3600) / 60;
            int remainingSeconds = seconds % 60;

            return $"{hours:D2}:{minutes:D2}:{remainingSeconds:D2}";
        }
    }
}
