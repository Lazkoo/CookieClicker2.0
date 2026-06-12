using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CookieClicker2._0
{
    public partial class Form1 : Form
    {
        int counter = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            counter = counter + 1;
            button1.Text = counter.ToString() + " Cookies ";
            if (counter == 25)
            {
                MessageBox.Show(" You have reached 25 cookies! ");
            }
            if (counter == 50)

            {
                MessageBox.Show(" You have reached 50 cookies! ");
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
