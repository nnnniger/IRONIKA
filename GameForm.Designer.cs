namespace IRONIKA_0_2
{
    partial class GameForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblLevelTitle = new Label();
            lblTimer = new Label();
            lblWordsTitle = new Label();
            lstWords = new ListBox();
            btnExit = new Button();
            dgvGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvGrid).BeginInit();
            SuspendLayout();
            // 
            // lblLevelTitle
            // 
            lblLevelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLevelTitle.ForeColor = Color.White;
            lblLevelTitle.Location = new Point(30, 20);
            lblLevelTitle.Name = "lblLevelTitle";
            lblLevelTitle.Size = new Size(700, 45);
            lblLevelTitle.TabIndex = 0;
            lblLevelTitle.Text = "\tУРОВЕНЬ 1";
            lblLevelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTimer
            // 
            lblTimer.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTimer.ForeColor = Color.FromArgb(220, 190, 100);
            lblTimer.Location = new Point(850, 20);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(200, 45);
            lblTimer.TabIndex = 1;
            lblTimer.Text = "00:00";
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWordsTitle
            // 
            lblWordsTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWordsTitle.ForeColor = Color.White;
            lblWordsTitle.Location = new Point(760, 110);
            lblWordsTitle.Name = "lblWordsTitle";
            lblWordsTitle.Size = new Size(280, 40);
            lblWordsTitle.TabIndex = 2;
            lblWordsTitle.Text = "НАЙДИ СЛОВА:";
            lblWordsTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lstWords
            // 
            lstWords.BackColor = Color.FromArgb(40, 40, 46);
            lstWords.BorderStyle = BorderStyle.None;
            lstWords.Font = new Font("Segoe UI", 13F);
            lstWords.ForeColor = Color.White;
            lstWords.FormattingEnabled = true;
            lstWords.Location = new Point(760, 160);
            lstWords.Name = "lstWords";
            lstWords.Size = new Size(280, 390);
            lstWords.TabIndex = 3;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(45, 45, 52);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(30, 650);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 45);
            btnExit.TabIndex = 4;
            btnExit.Text = "ВЫЙТИ";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // dgvGrid
            // 
            dgvGrid.AllowUserToAddRows = false;
            dgvGrid.AllowUserToDeleteRows = false;
            dgvGrid.AllowUserToResizeColumns = false;
            dgvGrid.AllowUserToResizeRows = false;
            dgvGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGrid.BackgroundColor = Color.FromArgb(40, 40, 46);
            dgvGrid.BorderStyle = BorderStyle.None;
            dgvGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrid.ColumnHeadersVisible = false;
            dgvGrid.GridColor = Color.FromArgb(65, 65, 75);
            dgvGrid.Location = new Point(30, 100);
            dgvGrid.MultiSelect = false;
            dgvGrid.Name = "dgvGrid";
            dgvGrid.ReadOnly = true;
            dgvGrid.RowHeadersVisible = false;
            dgvGrid.RowHeadersWidth = 51;
            dgvGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvGrid.Size = new Size(680, 520);
            dgvGrid.TabIndex = 5;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 35);
            ClientSize = new Size(1082, 703);
            Controls.Add(dgvGrid);
            Controls.Add(btnExit);
            Controls.Add(lstWords);
            Controls.Add(lblWordsTitle);
            Controls.Add(lblTimer);
            Controls.Add(lblLevelTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IRONIKA";
            ((System.ComponentModel.ISupportInitialize)dgvGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblLevelTitle;
        private Label lblTimer;
        private Label lblWordsTitle;
        private ListBox lstWords;
        private Button btnExit;
        private DataGridView dgvGrid;
    }
}