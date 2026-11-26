using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exception_ve_Mesajlar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int number1, number2, result;
                number1 = Convert.ToInt16(textBox1.Text);
                number2 = Convert.ToInt16(textBox2.Text);
                result = number1 * number2;
                label1.Text = result.ToString();
            }
            catch(Exception hata)
            {
                MessageBox.Show(hata.ToString());
            }
        }
    }
}
