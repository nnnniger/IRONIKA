namespace IRONIKA_0_2
{
    public partial class IRONIKA : Form
    {
        public IRONIKA()
        {
            InitializeComponent();
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            GameForm gameForm = new GameForm();

            gameForm.Show();

            this.Hide();
        }

    }
}
