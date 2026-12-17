using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace North_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 初始化表單元件。
            InitializeComponent();
        }

        // 取得使用者選擇的檔案名稱。
        private bool GetFileName(out string fileName)
        {
            fileName = string.Empty;

            // 顯示檔案選擇視窗，使用者取消時不進行後續處理。
            if (openFile.ShowDialog() != DialogResult.OK)
            {
                return false;
            }

            fileName = openFile.FileName;
            return true;
        }

        // 開啟指定檔案，並將國家資料顯示在清單中。
        private void GetCountries(string fileName)
        {
            // 先清除舊資料，避免重複顯示。
            countriesListBox.Items.Clear();

            try
            {
                // 將檔案中的每一行加入國家清單。
                foreach (string country in File.ReadAllLines(fileName))
                {
                    if (!string.IsNullOrWhiteSpace(country))
                    {
                        countriesListBox.Items.Add(country.Trim());
                    }
                }
            }
            catch (IOException ex)
            {
                // 顯示檔案讀取失敗的原因。
                MessageBox.Show("讀取檔案時發生錯誤：" + ex.Message,
                    "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                // 顯示沒有檔案存取權限的訊息。
                MessageBox.Show("無法存取檔案：" + ex.Message,
                    "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            // 按下按鈕時選取檔案並顯示國家資料。
            string fileName;

            if (GetFileName(out fileName))
            {
                GetCountries(fileName);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的視窗。
            this.Close();
        }

    }
}
