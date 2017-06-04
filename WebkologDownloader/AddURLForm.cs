using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace WebkologDownloader
{
    public partial class AddURLForm : Form
    {
        Form1 frmMain;
        UrlOperations uo = new UrlOperations();
        public AddURLForm() { InitializeComponent(); }

        private void btnCancel_Click(object sender, EventArgs e) { this.Close(); }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string inputText = tbURL.Text;
            List<string> allFoundUrls = uo.ExtractUrlsFromString(inputText);
            if (allFoundUrls.Count > 0)
            {
                string[] arrayValidURL = allFoundUrls.ToArray();
                foreach (string item in arrayValidURL)
                {
                    string fileName = uo.getFileName(item);
                    ListViewItem li = new ListViewItem(fileName);
                    DownloadTask task = new DownloadTask(item, fileName, frmMain.DownloadDirectory, li);
                    li.Tag = task;
                    li.SubItems.Add(uo.getExtension(fileName));
                    li.SubItems.Add("N/A"); //Size
                    li.SubItems.Add("Waiting"); //Status
                    li.SubItems.Add("N/A"); //Time Left
                    li.SubItems.Add("0%"); //Transfe Rate
                    uo.AddItemToListViewUniqueByTag(((Form1)Application.OpenForms["Form1"]).listViewFiles, li);
                    frmMain.currentDownloads.Add(task); 
                }
                this.Close();
            }
            else { MessageBox.Show("No valid URL found in the text.", "URL Analysis Result"); }
        }

        private void AddURLForm_Load(object sender, EventArgs e)
        {
            frmMain = frmMain = (Form1)Application.OpenForms["Form1"];
            LoadLanguage(false);
        }

        private void LoadLanguage(bool IsInternalFile)
        {
            try
            {
                StreamReader sr;
                if (IsInternalFile) { sr = new StreamReader(new MemoryStream(Properties.Resources.English)); }
                else
                {
                    string lngFile = frmMain.LanguageFile;
                    string LngFilePath = Application.StartupPath + @"\Languages\" + lngFile + ".lng";
                    if (File.Exists(LngFilePath))
                        sr = new StreamReader(LngFilePath);
                    else
                        sr = new StreamReader(new MemoryStream(Properties.Resources.English));
                }
                Configuration conf = new WebkologDownloader.Configuration(sr);
                sr.Close();
                this.Text = conf.GetValue("AU_FORM_TITLE");
                btnAdd.Text = conf.GetValue("MSG_BTN_OK");
                btnCancel.Text = conf.GetValue("MSG_BTN_CANCEL");
            }
            catch { LoadLanguage(true); }
        }
    }
}
