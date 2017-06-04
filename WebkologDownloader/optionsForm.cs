using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace WebkologDownloader
{
    public partial class optionsForm : Form
    {
        Form1 frmMain;
        string DownloadDirectory;
        public optionsForm() { InitializeComponent(); }

        private void optionsForm_Load(object sender, EventArgs e)
        {
            frmMain = (Form1)Application.OpenForms["Form1"];
            tbDownloadDirectory.Text = frmMain.DownloadDirectory;
            DownloadDirectory = tbDownloadDirectory.Text;
            LoadLanguage(false);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select the folder to save downloaded files.";
                fbd.ShowNewFolderButton = true;
                if (Directory.Exists(tbDownloadDirectory.Text))
                    fbd.SelectedPath = tbDownloadDirectory.Text;
                else
                    fbd.SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    tbDownloadDirectory.Text = fbd.SelectedPath;
                    DownloadDirectory = tbDownloadDirectory.Text;
                }
            }
        }

        private void tbDownloadDirectory_Leave(object sender, EventArgs e)
        {
            if (!Directory.Exists(tbDownloadDirectory.Text))
                tbDownloadDirectory.Text = DownloadDirectory;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            frmMain.DownloadDirectory = tbDownloadDirectory.Text;
            btnCancel_Click(sender, e);
        }

        private void btnCancel_Click(object sender, EventArgs e) { this.Close(); }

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
                this.Text = conf.GetValue("OPT_FORM_TITLE");
                btnOk.Text = conf.GetValue("MSG_BTN_OK");
                btnCancel.Text = conf.GetValue("MSG_BTN_CANCEL");
                btnBrowse.Text = conf.GetValue("BTN_BROWSE");
                label1.Text = conf.GetValue("LBL_DOWNLOAD_DIR") + ":";
            }
            catch { LoadLanguage(true); }
        }
    }
}
