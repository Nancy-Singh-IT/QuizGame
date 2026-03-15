using System;
using System.Windows.Forms;

namespace QuizGame
{
    public partial class MainForm : Form
    {
        private QuizManager quizManager;
        private RadioButton[] optionButtons;

        public MainForm()
        {
            InitializeComponent();

            btnSubmit.Click += btnSubmit_Click;
            btnNext.Click += btnNext_Click;
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            quizManager = new QuizManager();
            optionButtons = new RadioButton[] { rbOption1, rbOption2, rbOption3, rbOption4 };
            LoadQuestion();
        }

        private void LoadQuestion()
        {
            var question = quizManager.GetCurrentQuestion();
            lblQuestion.Text = question.Text;

            for (int i = 0; i < optionButtons.Length; i++)
            {
                optionButtons[i].Text = question.Options[i];
                optionButtons[i].Checked = false;
            }

            btnSubmit.Enabled = true;
            btnNext.Enabled = false;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int selectedIndex = -1;

            for (int i = 0; i < optionButtons.Length; i++)
            {
                if (optionButtons[i].Checked)
                {
                    selectedIndex = i;
                    break;
                }
            }

            if (selectedIndex == -1)
            {
                MessageBox.Show("Please select an option.");
                return;
            }

            bool isCorrect = quizManager.CheckAnswer(selectedIndex);
            if (isCorrect)
                MessageBox.Show("Correct!");
            else
                MessageBox.Show("Incorrect!");

            lblScore.Text = $"Score: {quizManager.Score}";
            btnSubmit.Enabled = false;
            btnNext.Enabled = true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (quizManager.MoveNext())
            {
                LoadQuestion();
            }
            else
            {
                // Quiz finished — open ResultForm
                this.Hide();

                var resultForm = new ResultForm(quizManager.Score, quizManager.Questions.Count);
                resultForm.ShowDialog();

                // Close MainForm (exit app) after result form closes
                this.Close();
            }
        }
    }
}
