using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace letterandnumber
{
    public partial class letternumber : Form
    {
        public letternumber()
        {
            InitializeComponent();
        }
        int letterCount = 0;
        int numberCount = 0;
        string letters;
        string numbers;
        Random random = new Random();

        private void letternumber_Load(object sender, EventArgs e)
        {
            BackColor = Color.FromArgb(109, 75, 67);
        }

        private void randomletter_Click(object sender, EventArgs e)
        {
            letterCount++;
            string[] alphanet = new string[]
            {
                "A", "B", "C", "D", "E", "F", "G", "H",
                "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R",
                "S", "T", "U", "V", "W", "X", "Y", "Z"
            };
            if (letterCount == 1)
            {
                letters = random.Next(0, alphanet.Length).ToString();
                Atxt.Text += alphanet[Convert.ToInt32(letters)];
            }
            else if (letterCount == 2)
            {
                letters = random.Next(0, alphanet.Length).ToString();
                Btxt.Text += alphanet[Convert.ToInt32(letters)];
            }
            else if (letterCount == 3)
            {
                letters = random.Next(0, alphanet.Length).ToString();
                Ctxt.Text += alphanet[Convert.ToInt32(letters)];
            }
            else if (letterCount == 4)
            {
                letters = random.Next(0, alphanet.Length).ToString();
                Dtxt.Text += alphanet[Convert.ToInt32(letters)];
            }
            else if (letterCount == 5)
            {
                letters = random.Next(0, alphanet.Length).ToString();
                Etxt.Text += alphanet[Convert.ToInt32(letters)];
            }
            else if (letterCount == 6)
            {
                letters = random.Next(0, alphanet.Length).ToString();
                Ftxt.Text += alphanet[Convert.ToInt32(letters)];
            }
            else if (letterCount == 7)
            {
                letters = random.Next(0, alphanet.Length).ToString();
                Gtxt.Text += alphanet[Convert.ToInt32(letters)];
            }
            else if (letterCount == 8)
            {
                letters = random.Next(0, alphanet.Length).ToString();
                Htxt.Text += alphanet[Convert.ToInt32(letters)];
            }
            else if (letterCount == 9)
            {
                Color.FromArgb(109, 75, 67);
                MessageBox.Show("You have reached the maximum number of letters");
                MessageBox.ReferenceEquals(letterCount, 0);
                DialogResult result = MessageBox.Show("Do you want to reset the letters?", "Reset Letters", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                if (result == DialogResult.OK)
                {
                    Application.Restart();
                }
                else if (result == DialogResult.Cancel)
                {
                    this.DialogResult = DialogResult.Cancel;
                }

            }

        }

        private void Randomnumber_Click(object sender, EventArgs e)
        {
            numberCount++;
            string[] alphanum = new string[]
            {
                "0", "1", "2", "3", "4", "5", "6", "7",
                "8", "9"
            };
            if (numberCount == 1)
            {
                numbers = random.Next(0, alphanum.Length).ToString();
                onetxt.Text += alphanum[Convert.ToInt32(numbers)];
            }
            else if (numberCount == 2)
            {
                numbers = random.Next(0, alphanum.Length).ToString();
                twotxt.Text += alphanum[Convert.ToInt32(numbers)];
            }
            else if (numberCount == 3)
            {
                numbers = random.Next(0, alphanum.Length).ToString();
                threetxt.Text += alphanum[Convert.ToInt32(numbers)];
            }
            else if (numberCount == 4)
            {
                numbers = random.Next(0, alphanum.Length).ToString();
                fourtxt.Text += alphanum[Convert.ToInt32(numbers)];
            }
            else if (numberCount == 5)
            {
                numbers = random.Next(0, alphanum.Length).ToString();
                fivetxt.Text += alphanum[Convert.ToInt32(numbers)];
            }
            else if (numberCount == 6)
            {
                numbers = random.Next(0, alphanum.Length).ToString();
                sixtxt.Text += alphanum[Convert.ToInt32(numbers)];
            }
            else if (numberCount == 7)
            {
                answertxt.Text = numbers + alphanum[Convert.ToInt32(numbers)];
            }
            else if (numberCount == 8)
            {
                Color.FromArgb(109, 75, 67);
                MessageBox.Show("You have reached the maximum number of numbers");
                MessageBox.ReferenceEquals(numberCount, 0);
                DialogResult result = MessageBox.Show("Do you want to reset the numbers?", "Reset Numbers", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
                if (result == DialogResult.OK)
                {
                    Application.Restart();
                }
                else if (result == DialogResult.Cancel)
                {
                    this.DialogResult = DialogResult.Cancel;
                }
            }
        }
    }
} 
