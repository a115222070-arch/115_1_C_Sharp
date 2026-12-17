using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace North_America
{
    static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}


        private void GetCountriesButton_Click(object sender, EventArgs e)
        {
            string fileName;
            getFileName(out fileName);
            GetCountries(fileName);
            
}

    private void getFileName(out string fileName)
{
    if (openFile.ShowDialog() == DialogResult.OK)
    {
        fileName = openFile.FileName;
    }
    else
    {
        fileName = string.Empty;
    }
}
        
        private void GetCountries(string fileName)
        {   try
            {
        string countryName:
                StreamReader inputFile = FileDialog.openText(fileName); 
                countriesListBox.Items.Clear();
                while (!inputFile.EndOfStream)
                {
                    countryName = inputFile.ReadLine();
                    countriesListBox.Items.Add(countryName);
                }      

            }
                catch (Exception ex)
            {
                MessageBox.Show("讀取檔案時發生錯誤: " + ex.Message);
            }   