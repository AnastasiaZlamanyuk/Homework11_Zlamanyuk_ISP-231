using System;
using System.Windows.Forms;
namespace Homework11_Zlamanyuk_ISP_231
{
    public partial class Form1 : Form
    {
        private string[] words = {"яхонт", "фетиш", "эстет", "фатум", "приют", "тайна" };
        private int correct = 0;
        private int incorrect = 0;
        private Random random = new Random();
        public Form1()
        {
            InitializeComponent();
            NextWord();
        }
        private void CheckWord()
        {
            string textbox = inputBox.Text.ToLower();
            string input = wordLBL.Text.ToLower();
            bool isTrue = true;
            if (textbox.Length != input.Length)
            {
                isTrue = false;
            }
            else
            {
                for (int i = 0; i < textbox.Length; i++)
                {
                    if (textbox[i] != input[i])
                    {
                        isTrue = false;
                        break;
                    }
                }
            }
            if (isTrue)
            {
                correct++;
            }
            else
            {
                incorrect++;
            }
            Updateresult();
            NextWord();
        }
        private void Updateresult()
        {
            rightLBL.Text = $"Правильных слов: {correct}";
            wrongLBL.Text = $"Неправильных слов: {incorrect}";
        }
        private void NextWord()
        {
            wordLBL.Text = words[random.Next(words.Length)];
            inputBox.Text = "";
        }
        private void inputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CheckWord();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void wrongLBL_Click(object sender, EventArgs e)
        {

        }

        private void wordLBL_Click(object sender, EventArgs e)
        {

        }
    }
}

