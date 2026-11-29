namespace IRONIKA_0_2
{
    partial class IRONIKA
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnStart = new Button();
            btnRules = new Button();
            btnLeaderboard = new Button();
            btnMusic = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 42F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(200, 85);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 90);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "IRONIKA";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblSubtitle.ForeColor = Color.FromArgb(190, 190, 200);
            lblSubtitle.Location = new Point(200, 175);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(600, 40);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "ИГРА СЛОВ НА ОСЕТИНСКОМ ЯЗЫКЕ";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.White;
            btnStart.Cursor = Cursors.Hand;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnStart.ForeColor = Color.FromArgb(30, 30, 35);
            btnStart.Location = new Point(350, 285);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(300, 60);
            btnStart.TabIndex = 2;
            btnStart.Text = "\tНАЧАТЬ ИГРУ";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnRules
            // 
            btnRules.BackColor = Color.FromArgb(45, 45, 52);
            btnRules.Cursor = Cursors.Hand;
            btnRules.FlatAppearance.BorderSize = 0;
            btnRules.FlatStyle = FlatStyle.Flat;
            btnRules.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRules.ForeColor = Color.White;
            btnRules.Location = new Point(375, 370);
            btnRules.Name = "btnRules";
            btnRules.Size = new Size(250, 50);
            btnRules.TabIndex = 3;
            btnRules.Text = "ПРАВИЛА";
            btnRules.UseVisualStyleBackColor = false;
            // 
            // btnLeaderboard
            // 
            btnLeaderboard.BackColor = Color.FromArgb(45, 45, 52);
            btnLeaderboard.Cursor = Cursors.Hand;
            btnLeaderboard.FlatAppearance.BorderSize = 0;
            btnLeaderboard.FlatStyle = FlatStyle.Flat;
            btnLeaderboard.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnLeaderboard.ForeColor = Color.White;
            btnLeaderboard.Location = new Point(375, 435);
            btnLeaderboard.Name = "btnLeaderboard";
            btnLeaderboard.Size = new Size(250, 50);
            btnLeaderboard.TabIndex = 4;
            btnLeaderboard.Text = "ТАБЛИЦА ЛИДЕРОВ";
            btnLeaderboard.UseVisualStyleBackColor = false;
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
            btnMusic.TabIndex = 5;
            btnMusic.Text = "♫";
            btnMusic.UseVisualStyleBackColor = false;
            // 
            // IRONIKA
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 35);
            ClientSize = new Size(982, 603);
            Controls.Add(btnMusic);
            Controls.Add(btnLeaderboard);
            Controls.Add(btnRules);
            Controls.Add(btnStart);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "IRONIKA";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IRONIKA";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnStart;
        private Button btnRules;
        private Button btnLeaderboard;
        private Button btnMusic;
    }
}
