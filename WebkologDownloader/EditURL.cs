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
    public partial class EditURL : Form
    {
        Form1 frmMain;
        ListViewItem li;
        private const int MIN_FILENAME_LENGTH = 1;
        private const int MAX_FILENAME_LENGTH = 250;

        public EditURL()
        {
            InitializeComponent();
            tbFileName.KeyPress += TbFileName_KeyPress;
            tbFileName.TextChanged += TbFileName_TextChanged;
            tbFileName.Leave += TbFileName_Leave;
        }

        private void EditURL_Load(object sender, EventArgs e)
        {
            frmMain = (Form1)Application.OpenForms["Form1"];
            li = frmMain.listViewFiles.SelectedItems[0];
            tbFileName.Text = li.Text;
            LoadLanguage(false);
        }

        private void button2_Click(object sender, EventArgs e) { this.Close(); }

        private void button1_Click(object sender, EventArgs e)
        {
            UrlOperations uo = new UrlOperations();
            li.Text = tbFileName.Text;
            li.SubItems[1].Text = uo.getExtension(tbFileName.Text);
            frmMain.listViewFiles.Items[li.Index] = li;
            this.Close();
        }

        private bool IsValidFileNameChar(char c) { return !Path.GetInvalidFileNameChars().Contains(c) && !char.IsControl(c); }

        private bool ValidateFileName(string fileName, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(fileName))
            {
                errorMessage = "File name cannot be empty or just spaces.";
                return false;
            }
            if (fileName.Length < MIN_FILENAME_LENGTH)
            {
                errorMessage = string.Format("File name must be at least {0} character(s) long.", MIN_FILENAME_LENGTH);
                return false;
            }
            if (fileName.Length > MAX_FILENAME_LENGTH)
            {
                errorMessage = string.Format("File name cannot exceed {0} characters.", MAX_FILENAME_LENGTH);
                return false;
            }
            char[] invalidChars = Path.GetInvalidFileNameChars();
            foreach (char c in invalidChars)
            {
                if (fileName.Contains(c))
                {
                    errorMessage = string.Format("File name contains invalid character(s). Avoid: {0}", string.Join("", invalidChars.Distinct()));
                    return false;
                }
            }
            return true;
        }

        private void TbFileName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!IsValidFileNameChar(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Invalid character for file name. Avoid: < > : \" / \\ | ? *", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TbFileName_TextChanged(object sender, EventArgs e)
        {
            string errorMessage;
            if (!ValidateFileName(tbFileName.Text, out errorMessage))
                tbFileName.BackColor = Color.LightCoral;
            else
                tbFileName.BackColor = SystemColors.Window;
        }

        private void TbFileName_Leave(object sender, EventArgs e)
        {
            string errorMessage;
            if (!ValidateFileName(tbFileName.Text, out errorMessage))
            {
                MessageBox.Show(errorMessage, "Invalid File Name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbFileName.Focus();
            }
        }

        private bool IsValidFileExtensionChar(char c)
        {
            char[] invalidChars = Path.GetInvalidFileNameChars();
            return !invalidChars.Contains(c) && !char.IsControl(c) && c != '.' && c != ' ';
        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            tbFileName.Text = li.Text;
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
                this.Text = conf.GetValue("EU_FORM_TITLE");
                label1.Text = conf.GetValue("LBL_FILENAME");
                btnDefault.Text = conf.GetValue("BTN_DEFAULT");
                btnOK.Text = conf.GetValue("MSG_BTN_OK");
                btnCancel.Text = conf.GetValue("MSG_BTN_CANCEL");
            }
            catch { LoadLanguage(true); }
        }

    }
}
