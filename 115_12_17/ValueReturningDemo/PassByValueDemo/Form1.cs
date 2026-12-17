using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int inputValue ;
            if (int.TryParse(txtOriginalValue.Text, out inputValue))
            {
                input = modifyValue(inputValue);
                lblModifiedValue.Text = inputValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。");
            }
        }

        private void modifyValue(ref int value)
        {
            value *= 10;
            lblEditingValue.Text = value.ToString();
            return value;
        }
    }
}
