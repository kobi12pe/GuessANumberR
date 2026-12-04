using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuessANumber
{
    public partial class Form1 : Form
    {
        private Random rand = new Random();
        public int num;
        public int numOfGuess = 0;
       

        public Form1()
        {
            InitializeComponent();
            num=rand.Next(0,10);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
           
        }

        private void btn_Click(object sender, EventArgs e )
        {
            
            if ((int)numUP.Value == num)
            {
               
                rtxt.BackColor = Color.LightGreen;
                MessageBox.Show("You guess correctly!");
                
                rtxt.AppendText("\nCORRECT!!!!!!!\n");
                rtxt.AppendText($"Number Of Guesses:{numOfGuess}\n");
                rtxt.AppendText("-----------------------------------------------------------------\n");
                btn.Enabled = false;



            }
            else
            {
                numOfGuess++;
                numGG.Text = numOfGuess.ToString();
                rtxt.BackColor=Color.LightCoral;
               
                rtxt.AppendText($"worng guess:{(int)numUP.Value}\n");

            }
        }

        private void btnr_Click(object sender, EventArgs e)
        {
            rtxt.Clear();
            numOfGuess = 0;
            numGG.Text = numOfGuess.ToString();
            rtxt.BackColor= Color.White;
            num = rand.Next(0, 10);
            btn.Enabled = true;
        }
    }
}
