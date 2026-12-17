namespace IRONIKA_0_2
{
    partial class VictoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblCrown = new Label();
            lblWinnerName = new Label();
            lblResultTitle = new Label();
            lblTotalTime = new Label();
            lblLeaderboardTitle = new Label();
            dgvLeaderboard = new DataGridView();
            btnMusic = new Button();
            btnBackToMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 42F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(190, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 75);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "IRONIKA";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblSubtitle.ForeColor = Color.FromArgb(190, 190, 200);
            lblSubtitle.Location = new Point(190, 100);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(600, 35);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "ПОЗДРАВЛЯЕМ! ВСЕ УРОВНИ ПРОЙДЕНЫ";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCrown
            // 
            lblCrown.Font = new Font("Segoe UI Emoji", 38F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblCrown.ForeColor = Color.FromArgb(220, 190, 100);
            lblCrown.Location = new Point(115, 190);
            lblCrown.Name = "lblCrown";
            lblCrown.Size = new Size(300, 65);
            lblCrown.TabIndex = 2;
            lblCrown.Text = "👑";
            lblCrown.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWinnerName
            // 
            lblWinnerName.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblWinnerName.ForeColor = Color.White;
            lblWinnerName.Location = new Point(45, 265);
            lblWinnerName.Name = "lblWinnerName";
            lblWinnerName.Size = new Size(440, 55);
            lblWinnerName.TabIndex = 3;
            lblWinnerName.Text = "ИМЯ ИГРОКА";
            lblWinnerName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblResultTitle
            // 
            lblResultTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblResultTitle.ForeColor = Color.FromArgb(190, 190, 200);
            lblResultTitle.Location = new Point(45, 350);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(440, 30);
            lblResultTitle.TabIndex = 4;
            lblResultTitle.Text = "ОБЩЕЕ ВРЕМЯ ПРОХОЖДЕНИЯ";
            lblResultTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalTime
            // 
            lblTotalTime.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTotalTime.ForeColor = Color.FromArgb(220, 190, 100);
            lblTotalTime.Location = new Point(45, 385);
            lblTotalTime.Name = "lblTotalTime";
            lblTotalTime.Size = new Size(440, 60);
            lblTotalTime.TabIndex = 5;
            lblTotalTime.Text = "00:00:00";
            lblTotalTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLeaderboardTitle
            // 
            lblLeaderboardTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblLeaderboardTitle.ForeColor = Color.White;
            lblLeaderboardTitle.Location = new Point(520, 160);
            lblLeaderboardTitle.Name = "lblLeaderboardTitle";
            lblLeaderboardTitle.Size = new Size(410, 45);
            lblLeaderboardTitle.TabIndex = 6;
            lblLeaderboardTitle.Text = "ТАБЛИЦА ЛИДЕРОВ";
            lblLeaderboardTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvLeaderboard
            // 
            dgvLeaderboard.AllowUserToAddRows = false;
            dgvLeaderboard.AllowUserToDeleteRows = false;
            dgvLeaderboard.AllowUserToResizeColumns = false;
            dgvLeaderboard.AllowUserToResizeRows = false;
            dgvLeaderboard.BackgroundColor = Color.FromArgb(40, 40, 46);
            dgvLeaderboard.BorderStyle = BorderStyle.None;
            dgvLeaderboard.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvLeaderboard.ColumnHeadersHeight = 38;
            dgvLeaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLeaderboard.EnableHeadersVisualStyles = false;
            dgvLeaderboard.GridColor = Color.FromArgb(65, 65, 75);
            dgvLeaderboard.Location = new Point(520, 210);
            dgvLeaderboard.MultiSelect = false;
            dgvLeaderboard.Name = "dgvLeaderboard";
            dgvLeaderboard.ReadOnly = true;
            dgvLeaderboard.RowHeadersVisible = false;
            dgvLeaderboard.RowTemplate.Height = 36;
            dgvLeaderboard.ScrollBars = ScrollBars.Vertical;
            dgvLeaderboard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeaderboard.Size = new Size(410, 300);
            dgvLeaderboard.TabIndex = 7;
            dgvLeaderboard.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 46);
            dgvLeaderboard.DefaultCellStyle.ForeColor = Color.White;
            dgvLeaderboard.DefaultCellStyle.SelectionBackColor = Color.FromArgb(55, 55, 65);
            dgvLeaderboard.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvLeaderboard.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvLeaderboard.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 52);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(220, 190, 100);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLeaderboard.Columns.Add("colPlace", "№");
            dgvLeaderboard.Columns.Add("colName", "ИГРОК");
            dgvLeaderboard.Columns.Add("colTime", "ВРЕМЯ");
            dgvLeaderboard.Columns[0].Width = 45;
            dgvLeaderboard.Columns[1].Width = 215;
            dgvLeaderboard.Columns[2].Width = 125;
            dgvLeaderboard.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLeaderboard.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // 
            // btnMusic
            // 
            btnMusic.BackColor = Color.FromArgb(45, 45, 52);
            btnMusic.Cursor = Cursors.Hand;
            btnMusic.FlatAppearance.BorderSize = 0;
            btnMusic.FlatStyle = FlatStyle.Flat;
            btnMusic.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnMusic.ForeColor = Color.White;
            btnMusic.Location = new Point(920, 20);
            btnMusic.Name = "btnMusic";
            btnMusic.Size = new Size(45, 45);
            btnMusic.TabIndex = 8;
            btnMusic.Text = "♫";
            btnMusic.UseVisualStyleBackColor = false;
            // 
            // btnBackToMenu
            // 
            btnBackToMenu.BackColor = Color.FromArgb(45, 45, 52);
            btnBackToMenu.Cursor = Cursors.Hand;
            btnBackToMenu.DialogResult = DialogResult.OK;
            btnBackToMenu.FlatAppearance.BorderSize = 0;
            btnBackToMenu.FlatStyle = FlatStyle.Flat;
            btnBackToMenu.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnBackToMenu.ForeColor = Color.White;
            btnBackToMenu.Location = new Point(135, 500);
            btnBackToMenu.Name = "btnBackToMenu";
            btnBackToMenu.Size = new Size(260, 48);
            btnBackToMenu.TabIndex = 9;
            btnBackToMenu.Text = "ВЕРНУТЬСЯ В МЕНЮ";
            btnBackToMenu.UseVisualStyleBackColor = false;
            // 
            // VictoryForm
            // 
            AcceptButton = btnBackToMenu;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 35);
            ClientSize = new Size(982, 603);
            Controls.Add(btnBackToMenu);
            Controls.Add(btnMusic);
            Controls.Add(dgvLeaderboard);
            Controls.Add(lblLeaderboardTitle);
            Controls.Add(lblTotalTime);
            Controls.Add(lblResultTitle);
            Controls.Add(lblWinnerName);
            Controls.Add(lblCrown);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "VictoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IRONIKA";
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblCrown;
        private Label lblWinnerName;
        private Label lblResultTitle;
        private Label lblTotalTime;
        private Label lblLeaderboardTitle;
        private DataGridView dgvLeaderboard;
        private Button btnMusic;
        private Button btnBackToMenu;
    }
}
