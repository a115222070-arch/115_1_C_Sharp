using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // 提撥比例常數欄位
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            InitializeComponent();
        }

        // InputIsValid 方法會轉換使用者輸入，並將結果儲存於參考傳遞的引數中。
        // 如果轉換成功，方法會回傳 true，否則回傳 false。


        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay = 0m, bonus = 0m;

            if (InputIsValid(ref grossPay, ref bonus))
            {
                decimal contribution = CalculateContribution(grossPay, bonus);

                contributionLabel.Text = contribution.ToString("C");    
            }
        }

        private bool InputIsValid(ref decimal grossPay, ref decimal bonus)
        {
             bool isValid = true;
            if (decimal.TryParse(grossPayTextBox.Text, out grossPay))
            {
                if (decimal.TryParse(bonusTextBox.Text, out bonus))
                {
                    isValid = true;
                }
                else
                {
                    isValid = false;
                    MessageBox.Show("獎金格式錯誤");
                    clearInterface();
                }
            }
            else
            {
                isValid = false;
                MessageBox.Show("總薪資格式錯誤");
                clearInterface();
            }
            return isValid;
        }

        private decimal CalculateContribution(decimal grossPay, decimal bonus)
        {
            return (grossPay + bonus) * CONTRIB_RATE;
        }

        private void clearInterface()
        {
            grossPayTextBox.Clear();
            bonusTextBox.Clear();
            contributionLabel.Text = string.Empty;
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}
