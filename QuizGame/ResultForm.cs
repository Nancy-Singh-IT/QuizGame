using System;
using System.Windows.Forms;

namespace QuizGame
{
    public partial class ResultForm : Form
    {
        public ResultForm(int score, int totalQuestions)
        {
            InitializeComponent();

            lblResultMessage.Text = $"Congratulations! You scored {score} out of {totalQuestions}.";
            btnClose.Click += btnClose_Click;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

