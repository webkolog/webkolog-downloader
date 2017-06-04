using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace WebkologDownloader
{
    public partial class Form1 : Form
    {
        Configuration WdConfig;
        Configuration languageConfig;
        UrlOperations uo;
        internal List<DownloadTask> currentDownloads;
        internal bool ApplyAppWin;
        internal string LanguageFile;
        private int sortColumn = -1;
        internal string lng_warning, lng_error, lng_info, lng_running, lng_columns, lngStsLblText, lng_stsFilesDownloading, lng_stsFilesDownloaded, lng_stsProcessing, lng_stsStopped, lng_completeChangeFilesHeader, lng_completeChangeFiles, DownloadDirectory;
        private Rectangle _headerRect;
        const string comName = "Webkolog";
        private static ColumnHeader[] GetOrderedHeaders(ListView lv)
        {
            ColumnHeader[] arr = new ColumnHeader[lv.Columns.Count];
            foreach (ColumnHeader header in lv.Columns) { arr[header.DisplayIndex] = header; }
            return arr;
        }
        private void regularListViewMenu_Opening(object sender, CancelEventArgs e)
        {
            EnumChildWindows(listViewFiles.Handle, new EnumWinCallBack(EnumWindowCallBack), IntPtr.Zero);
            if (_headerRect.Contains(Control.MousePosition))
            {
                e.Cancel = true;
                int xoffset = Control.MousePosition.X - _headerRect.Left;
                int sum = 0;
                foreach (ColumnHeader header in GetOrderedHeaders(listViewFiles))
                {
                    sum += header.Width;
                    if (sum > xoffset)
                    {
                        HandleRightClickOnHeader(header);
                        break;
                    }
                }
            }
            else { }
        }
        private void HandleRightClickOnHeader(ColumnHeader header)
        {
            headerMenu.Items[0].Text = lng_columns;
            headerMenu.Show(Control.MousePosition);
        }
        private bool EnumWindowCallBack(IntPtr hwnd, IntPtr lParam)
        {
            RECT rct;
            if (!GetWindowRect(hwnd, out rct))
            { _headerRect = Rectangle.Empty; }
            else
            { _headerRect = new Rectangle(rct.Left, rct.Top, rct.Right - rct.Left, rct.Bottom - rct.Top); }
            return false; // Stop the enum
        }
        private delegate bool EnumWinCallBack(IntPtr hwnd, IntPtr lParam);
        [DllImport("user32.Dll")]
        private static extern int EnumChildWindows(IntPtr hWndParent, EnumWinCallBack callBackFunc, IntPtr lParam);
        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public Form1()
        {
            InitializeComponent();
            uo = new UrlOperations();
            currentDownloads = new List<DownloadTask>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Webkolog Downloader";
            listViewFiles.Columns.Clear();
            listViewFiles.Columns.Add("File Name");
            listViewFiles.Columns.Add("Extension");
            listViewFiles.Columns.Add("Size");
            listViewFiles.Columns.Add("Status");
            listViewFiles.Columns.Add("Time Left");
            listViewFiles.Columns.Add("Transfer Rate");
            LoWdConfig(false);
            LoadLanguageFiles();
            SelectLanguage(LanguageFile);
            bool IsAppOpen = false;
            Mutex m = new Mutex(true, this.Text, out IsAppOpen);
            if (!IsAppOpen)
            {
                MessageBox.Show(lng_running.Replace("%s", this.Text), lng_warning, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.Exit();
            }
            listViewFiles.SmallImageList = imageList1;
            listViewFiles.GridLines = true;
            listViewFiles.View = View.Details;
            listViewFiles.Dock = DockStyle.Fill;
            listViewFiles.MultiSelect = false;
            toolStripStatusLabelFiles.Text = lngStsLblText.Replace("%c", "0");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            int colCount = listViewFiles.Columns.Count;
            string[] strRows = new string[colCount];
            int frmWidth = this.Width;
            for (int i = 0; i < colCount; i++)
                strRows[i] = listViewFiles.Columns[i].Index + "," + listViewFiles.Columns[i].DisplayIndex + "," + listViewFiles.Columns[i].Width;
            string strData = strRows.Aggregate((a, b) => string.Concat(a, "|", b));
            WdConfig.SetValue("WindowState", this.WindowState.ToString());
            WdConfig.SetValue("ColumnData", strData);
            WdConfig.SetValue("ApplyAppWin", ApplyAppWin.ToString());
            WdConfig.SetValue("Language", LanguageFile);
            WdConfig.SetValue("DownloadDirectory", DownloadDirectory);
            string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), comName, this.Text);
            if (!Directory.Exists(appDataPath))
                Directory.CreateDirectory(appDataPath);
            string settingsFilePath = Path.Combine(appDataPath, "settings.ini");
            TextWriter tw = File.CreateText(settingsFilePath);
            WdConfig.Save(tw);
            tw.Close();
        }

        private bool IsUrlValid(string url)
        {
            string pattern = @"^(http|https|ftp|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            return reg.IsMatch(url);
        }

        private string ReadableByte(long len)
        {
            string[] sizes = { "Byte", "KB", "MB", "GB", "TB", "PB", "EB", "ZB" };
            int order = 0;
            while (len >= 1024 && order + 1 < sizes.Length)
            {
                order++;
                len = len / 1024;
            }
            return String.Format("{0:0.##} {1}", len, sizes[order]);
        }

        private void LoadLanguageFiles()
        {
            try
            {
                string langFilePath = Application.StartupPath + @"\Languages\";
                string[] lngFiles = Directory.GetFiles(langFilePath, "*.lng");
                Image img = new Bitmap(1, 1);
                foreach (string lngFile in lngFiles)
                {
                    string lngName = Path.GetFileNameWithoutExtension(lngFile);
                    ToolStripMenuItem tsmi = new ToolStripMenuItem(lngName, img, englishToolStripMenuItem_Click);
                    tsmi.DisplayStyle = ToolStripItemDisplayStyle.Text;
                    languagesToolStripMenuItem.DropDownItems.Add(tsmi);
                }
            }
            catch { }
        }

        private void SelectLanguage(string lngFile)
        {
            try
            {
                string LngFilePath = Application.StartupPath + @"\Languages\" + lngFile + ".lng";
                StreamReader sr;
                if (File.Exists(LngFilePath))
                {
                    sr = new StreamReader(LngFilePath);
                    LanguageFile = lngFile;
                }
                else
                {
                    sr = new StreamReader(new MemoryStream(Properties.Resources.English));
                    LanguageFile = "English";
                }
                foreach (ToolStripMenuItem item in languagesToolStripMenuItem.DropDownItems)
                {
                    item.Checked = false;
                    if (item.Text == LanguageFile)
                        item.Checked = true;
                }
                languageConfig = new Configuration(sr);
                sr.Close();
                fileToolStripMenuItem.Text = languageConfig.GetValue("MNU_FILE");
                addLinkToolStripMenuItem.Text = languageConfig.GetValue("MNU_AURL");
                addFromCopyboardToolStripMenuItem.Text = languageConfig.GetValue("MNU_AURLCBOARD");
                openToolStripMenuItem.Text = languageConfig.GetValue("MNU_OPEN");
                saveToolStripMenuItem.Text = languageConfig.GetValue("MNU_SAVE");
                exitToolStripMenuItem.Text = languageConfig.GetValue("MNU_EXIT");
                toolsToolStripMenuItem.Text = languageConfig.GetValue("MNU_TOOLS");
                optionsToolStripMenuItem.Text = languageConfig.GetValue("MNU_OPT");
                columnsToolStripMenuItem.Text = languageConfig.GetValue("MNU_COLUMNS");
                languagesToolStripMenuItem.Text = languageConfig.GetValue("MNU_LANG");
                helpToolStripMenuItem.Text = languageConfig.GetValue("MNU_HELP");
                documentationToolStripMenuItem.Text = languageConfig.GetValue("MNU_HELPDOC");
                supportToolStripMenuItem.Text = languageConfig.GetValue("MNU_SUPPORT");
                checkForUpdatesToolStripMenuItem.Text = languageConfig.GetValue("MNU_UPDATE");
                aboutToolStripMenuItem.Text = languageConfig.GetValue("MNU_ABOUT");
                sbtnStartDownload.Text = languageConfig.GetValue("SBTN_START");
                sbtnPauseDownload.Text = languageConfig.GetValue("SBTN_PAUSE");
                sbtnStopDownload.Text = languageConfig.GetValue("SBTN_STOP");
                sbtnMoveFirst.Text = languageConfig.GetValue("SBTN_FIRST");
                sbtnMoveUp.Text = languageConfig.GetValue("SBTN_MUP");
                sbtnMoveDown.Text = languageConfig.GetValue("SBTN_MDOWN");
                sbtnMoveLast.Text = languageConfig.GetValue("SBTN_LAST");
                listViewFiles.Columns[0].Text = languageConfig.GetValue("LV_FILENAME");
                listViewFiles.Columns[1].Text = languageConfig.GetValue("LV_EXTENSION");
                listViewFiles.Columns[2].Text = languageConfig.GetValue("LV_SIZE");
                listViewFiles.Columns[3].Text = languageConfig.GetValue("LV_STATUS");
                listViewFiles.Columns[4].Text = languageConfig.GetValue("LV_TIMELEFT");
                listViewFiles.Columns[5].Text = languageConfig.GetValue("LV_TRANSFER");
                lng_warning = languageConfig.GetValue("MSG_HEADER_WARNING");
                lng_error = languageConfig.GetValue("MSG_HEADER_ERROR");
                lng_info = languageConfig.GetValue("MSG_HEADER_INFO");
                lng_running = languageConfig.GetValue("MSG_ALREADY_RUNNING");
                lng_columns = languageConfig.GetValue("MNU_COLUMNS");
                lngStsLblText = languageConfig.GetValue("TSS_FILES");
                lng_stsFilesDownloading = languageConfig.GetValue("TSS_STATUS_DOWNLOADING");
                lng_stsFilesDownloaded = languageConfig.GetValue("TSS_STATUS_DOWNLOADED");
                lng_stsProcessing = languageConfig.GetValue("TSS_STATUS_PAUSED");
                lng_stsStopped = languageConfig.GetValue("TSS_STATUS_STOPPED");
                lng_completeChangeFilesHeader = languageConfig.GetValue("MSG_COMPLETED_HEADER");
                lng_completeChangeFiles = languageConfig.GetValue("MSG_COMPLETED");
            }
            catch
            {
                MessageBox.Show(lngFile + " language file is damaged or not found!");
                SelectLanguage("English");
            }
        }

        private void LoWdConfig(bool IsInternalFile)
        {
            string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), comName, this.Text);
            if (!Directory.Exists(appDataPath))
                Directory.CreateDirectory(appDataPath);
            string settingFile = Path.Combine(appDataPath, "settings.ini");
            StreamReader sr = new StreamReader(new MemoryStream(Properties.Resources.AdSettings));
            if (File.Exists(settingFile)) { sr = new StreamReader(settingFile); }
            else
            {
                using (FileStream fs = File.Create(settingFile))
                {
                    Byte[] info = Properties.Resources.AdSettings;
                    fs.Write(info, 0, info.Length);
                }
            }
            WdConfig = new Configuration(sr);
            sr.Close();
            if (WdConfig.GetValue("WindowState") == "Maximized")
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
            LanguageFile = WdConfig.GetValue("Language");
            ApplyAppWin = Convert.ToBoolean(WdConfig.GetValue("ApplyAppWin"));
            DownloadDirectory = WdConfig.GetValue("DownloadDirectory") == "" ? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads" : WdConfig.GetValue("DownloadDirectory");
            string[] lvColumns = WdConfig.GetValue("ColumnData").Split('|');
            int lvColCount = lvColumns.Length;
            double[] lvwCols = new double[lvColCount];
            for (int i = 0; i < lvColCount; i++)
            {
                int[] lvCol = Array.ConvertAll(lvColumns[i].Split(','), int.Parse);
                listViewFiles.Columns[i].DisplayIndex = lvCol[1];
                listViewFiles.Columns[i].Width = lvCol[2];
            }
        }

        private void listViewFiles_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (sortColumn != -1)
                listViewFiles.Columns[sortColumn].ImageIndex = 2;
            if (e.Column != sortColumn)
            {
                sortColumn = e.Column;
                listViewFiles.Sorting = SortOrder.Ascending;
                listViewFiles.Columns[e.Column].ImageIndex = 0;
            }
            else
            {
                if (listViewFiles.Sorting == SortOrder.Ascending)
                {
                    listViewFiles.Sorting = SortOrder.Descending;
                    listViewFiles.Columns[e.Column].ImageIndex = 1;
                }
                else
                {
                    listViewFiles.Sorting = SortOrder.Ascending;
                    listViewFiles.Columns[e.Column].ImageIndex = 0;
                }
            }
            listViewFiles.Sort();
            this.listViewFiles.ListViewItemSorter = new ListViewItemComparer(e.Column, listViewFiles.Sorting);
        }

        private void listViewFiles_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            e.Cancel = true;
            if (listViewFiles.Columns[e.ColumnIndex].Width == 0)
                e.NewWidth = 0;
        }

        private void addLinkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddURLForm frmAddURL = new AddURLForm();
            frmAddURL.StartPosition = FormStartPosition.CenterScreen;
            frmAddURL.MaximizeBox = false;
            frmAddURL.MinimizeBox = false;
            frmAddURL.FormBorderStyle = FormBorderStyle.FixedSingle;
            frmAddURL.Icon = this.Icon;
            frmAddURL.ShowDialog(this);
        }

        private void addFromCopyboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string inputText = Clipboard.GetText();
            List<string> allFoundUrls = uo.ExtractUrlsFromString(inputText);
            if (allFoundUrls.Count > 0)
            {
                string[] arrayValidURL = allFoundUrls.ToArray();
                foreach (string item in arrayValidURL)
                {
                    string fileName = uo.getFileName(item);
                    ListViewItem li = new ListViewItem(fileName);
                    li.SubItems.Add(uo.getExtension(fileName));
                    li.SubItems.Add("N/A");
                    li.SubItems.Add("N/A");
                    li.SubItems.Add("N/A");
                    li.SubItems.Add("0%");
                    DownloadTask task = new DownloadTask(item, fileName, DownloadDirectory, li);
                    li.Tag = task;
                    uo.AddItemToListViewUniqueByTag(listViewFiles, li);
                    currentDownloads.Add(task);
                }
            }
            else
            {
                MessageBox.Show(languageConfig.GetValue("MB_MSG_NOVALURL"), languageConfig.GetValue("MB_TIT_NOLAVURL"));
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Webkolog Download Files (*.wdf)|*.wdf|XML Files (*.xml)|*.xml|All files (*.*)|*.*";
                ofd.Title = "Open WDF Download List";
                ofd.Multiselect = false;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XDocument doc = XDocument.Load(ofd.FileName);
                        if (doc.Root.Name != "DownloadList")
                        {
                            MessageBox.Show(languageConfig.GetValue("MB_MSG_INVALFORMAT"), languageConfig.GetValue("MB_TIT_ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        listViewFiles.BeginUpdate();
                        foreach (XElement itemElement in doc.Root.Elements("DownloadItem"))
                        {
                            string fileName, url = "", extension = "";
                            if (itemElement.Element("FileName").Value != "")
                                fileName = itemElement.Element("FileName").Value;
                            else
                                fileName = "Unknown";
                            if (itemElement.Element("URL").Value != null)
                                url = itemElement.Element("URL").Value;
                            if (itemElement.Element("Extension").Value != null)
                                extension = itemElement.Element("Extension").Value;
                            if (string.IsNullOrEmpty(url)) continue;
                            ListViewItem li = new ListViewItem(fileName);
                            li.SubItems.Add(extension);
                            li.SubItems.Add("N/A");
                            li.SubItems.Add("Waiting");
                            li.SubItems.Add("N/A");
                            li.SubItems.Add("0%");
                            DownloadTask task = new DownloadTask(url, fileName, DownloadDirectory, li);
                            li.Tag = task;
                            uo.AddItemToListViewUniqueByTag(listViewFiles, li);
                            currentDownloads.Add(task);
                        }
                        MessageBox.Show(languageConfig.GetValue("MB_MSG_LISTADDED"), languageConfig.GetValue("MB_TIT_SUCCESS"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show(languageConfig.GetValue("MB_MSG_ERROROPENFILE") + ": " + ex.Message, languageConfig.GetValue("MB_TIT_ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    finally { listViewFiles.EndUpdate(); }
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Webkolog Download Files (*.wdf)|*.wdf|XML Files (*.xml)|*.xml|All files (*.*)|*.*";
                sfd.Title = "Save Download List as WDF";
                sfd.FileName = "DownloadList.wdf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XDocument doc = new XDocument(new XElement("DownloadList"));
                        foreach (ListViewItem item in listViewFiles.Items)
                        {
                            DownloadTask task = item.Tag as DownloadTask;
                            if (task == null) continue;
                            string fileName = task.FileName;
                            string url = task.Url;
                            string extension = task.ListItem.SubItems.Count > 1 ? task.ListItem.SubItems[1].Text : string.Empty;
                            if (string.IsNullOrEmpty(url))
                                continue;
                            XElement downloadItem = new XElement("DownloadItem", new XElement("FileName", fileName), new XElement("URL", url), new XElement("Extension", extension)
                            );
                            doc.Root.Add(downloadItem);
                        }
                        doc.Save(sfd.FileName);
                        MessageBox.Show(languageConfig.GetValue("MB_MSG_LISTSAVED"), languageConfig.GetValue("MB_TIT_SUCCESS"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show(languageConfig.GetValue("MB_MSG_ERRORSAVEFILE") + ": " + ex.Message, languageConfig.GetValue("MB_TIT_ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e) { Application.Exit(); }

        private void openForm(Form frm)
        {
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.MaximizeBox = false;
            frm.MinimizeBox = false;
            frm.FormBorderStyle = FormBorderStyle.FixedSingle;
            frm.Icon = this.Icon;
            frm.ShowDialog(this);
        }

        private void optionsToolStripMenuItem_Click(object sender, EventArgs e) { openForm(new optionsForm()); }

        private void columnsToolStripMenuItem_Click(object sender, EventArgs e) { openForm(new EditColumns()); }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e) { SelectLanguage((sender as ToolStripItem).Text); }

        private void documentationToolStripMenuItem_Click(object sender, EventArgs e) { Process.Start("https://en.webkolog.net/p/webkolog-downloader.html"); }

        private void supportToolStripMenuItem_Click(object sender, EventArgs e) { Process.Start("https://en.webkolog.net/p/contact.html"); }

        private void checkForUpdatesToolStripMenuItem_Click(object sender, EventArgs e) { Process.Start("https://en.webkolog.net/p/webkolog-downloader.html"); }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox1 ab = new AboutBox1();
            ab.ShowDialog(this);
        }

        private void sbtnStartDownload_Click(object sender, EventArgs e)
        {
            // Eğer seçili öğeler varsa sadece onları başlat
            if (listViewFiles.SelectedItems.Count > 0)
            {
                foreach (ListViewItem selectedItem in listViewFiles.SelectedItems)
                {
                    DownloadTask task = selectedItem.Tag as DownloadTask;
                    if (task != null)
                    {
                        task.StartDownload();
                    }
                }
            }
            else // Hiçbir öğe seçili değilse, tüm beklemedeki indirmeleri başlat
            {
                foreach (DownloadTask task in currentDownloads)
                {
                    // Yalnızca henüz başlamamış veya durdurulmuş/hata vermiş görevleri başlat
                    if (task.Status == DownloadTask.DownloadStatus.Waiting ||
                        task.Status == DownloadTask.DownloadStatus.Stopped ||
                        task.Status == DownloadTask.DownloadStatus.Error ||
                        task.Status == DownloadTask.DownloadStatus.Paused) // Duraklatılmışsa da başlat
                    {
                        task.StartDownload();
                    }
                }
            }
        }

        private void sbtnPauseDownload_Click(object sender, EventArgs e)
        {
            // Eğer seçili öğeler varsa sadece onları duraklat
            if (listViewFiles.SelectedItems.Count > 0)
            {
                foreach (ListViewItem selectedItem in listViewFiles.SelectedItems)
                {
                    DownloadTask task = selectedItem.Tag as DownloadTask;
                    if (task != null)
                    {
                        task.PauseDownload();
                    }
                }
            }
            else // Hiçbir öğe seçili değilse, tüm aktif indirmeleri duraklat
            {
                foreach (DownloadTask task in currentDownloads)
                {
                    if (task.Status == DownloadTask.DownloadStatus.Downloading)
                    {
                        task.PauseDownload();
                    }
                }
            }
        }
        private void sbtnStopDownload_Click(object sender, EventArgs e)
        {
            // Eğer seçili öğeler varsa sadece onları durdur
            if (listViewFiles.SelectedItems.Count > 0)
            {
                foreach (ListViewItem selectedItem in listViewFiles.SelectedItems)
                {
                    DownloadTask task = selectedItem.Tag as DownloadTask;
                    if (task != null)
                    {
                        task.StopDownload();
                    }
                }
            }
            else // Hiçbir öğe seçili değilse, tüm indirmeleri durdur
            {
                foreach (DownloadTask task in currentDownloads)
                {
                    if (task.Status == DownloadTask.DownloadStatus.Downloading ||
                        task.Status == DownloadTask.DownloadStatus.Paused)
                    {
                        task.StopDownload();
                    }
                }
            }
        }

        private void sbtnMoveFirst_Click(object sender, EventArgs e)
        {
            if (listViewFiles.Items.Count == 0 || listViewFiles.SelectedItems.Count == 0)
                return;
            ListViewItem selectedItem = listViewFiles.SelectedItems[0];
            ListViewItem firstItem = listViewFiles.Items[0];
            if (selectedItem == firstItem)
                return;
            listViewFiles.BeginUpdate();
            try
            {
                listViewFiles.Items.Remove(selectedItem);
                listViewFiles.Items.Insert(0, selectedItem);
                selectedItem.Selected = true;
                selectedItem.EnsureVisible();
            }
            finally { listViewFiles.EndUpdate(); }
        }

        private void sbtnMoveUp_Click(object sender, EventArgs e)
        {
            if (listViewFiles.Items.Count == 0 || listViewFiles.SelectedItems.Count == 0)
                return;
            ListViewItem selectedItem = listViewFiles.SelectedItems[0];
            int selectedIndex = selectedItem.Index;
            if (selectedIndex == 0)
                return;
            int prevIndex = selectedIndex - 1;
            ListViewItem prevItem = listViewFiles.Items[prevIndex];
            listViewFiles.BeginUpdate();
            try
            {
                listViewFiles.Items.Remove(selectedItem);
                listViewFiles.Items.Remove(prevItem);
                listViewFiles.Items.Insert(prevIndex, selectedItem);
                listViewFiles.Items.Insert(selectedIndex, prevItem);
                selectedItem.Selected = true;
                selectedItem.EnsureVisible();
            }
            finally { listViewFiles.EndUpdate(); }
        }

        private void sbtnMoveDown_Click(object sender, EventArgs e)
        {
            int liCount = listViewFiles.Items.Count;
            if (liCount == 0 || listViewFiles.SelectedItems.Count == 0)
                return;
            ListViewItem selectedItem = listViewFiles.SelectedItems[0];
            int selectedIndex = selectedItem.Index;
            if (selectedIndex == liCount - 1)
                return;
            int nextIndex = selectedIndex + 1;
            ListViewItem nextItem = listViewFiles.Items[nextIndex];
            listViewFiles.BeginUpdate();
            try
            {
                listViewFiles.Items.Remove(selectedItem);
                listViewFiles.Items.Remove(nextItem);
                listViewFiles.Items.Insert(selectedIndex, nextItem);
                listViewFiles.Items.Insert(nextIndex, selectedItem);
                selectedItem.Selected = true;
                selectedItem.EnsureVisible();
            }
            finally { listViewFiles.EndUpdate(); }
        }

        private void sbtnMoveLast_Click(object sender, EventArgs e)
        {
            if (listViewFiles.Items.Count == 0 || listViewFiles.SelectedItems.Count == 0)
                return;
            ListViewItem selectedItem = listViewFiles.SelectedItems[0];
            ListViewItem lastItem = listViewFiles.Items[listViewFiles.Items.Count - 1];
            if (selectedItem == lastItem)
                return;
            listViewFiles.BeginUpdate();
            try
            {
                listViewFiles.Items.Remove(selectedItem);
                listViewFiles.Items.Add(selectedItem);
                selectedItem.Selected = true;
                selectedItem.EnsureVisible();
            }
            finally { listViewFiles.EndUpdate(); }
        }

        private void sbtnAddURL_Click(object sender, EventArgs e) { addLinkToolStripMenuItem_Click(sender, e); }

        private void sbtnAddURLfromCopyboard_Click(object sender, EventArgs e) { addFromCopyboardToolStripMenuItem_Click(sender, e); }

        private void toolStripMenuItemRemove_Click(object sender, EventArgs e)
        {
            if (listViewFiles.Items.Count == 0 || listViewFiles.SelectedItems.Count == 0)
                return;
            ListViewItem li = listViewFiles.SelectedItems[0];
            listViewFiles.Items.Remove(li);
        }

        private void removeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listViewFiles.Items.Count == 0)
                return;
            listViewFiles.Items.Clear();
        }

        private void toolStripMenuItemEdit_Click(object sender, EventArgs e)
        {
            if (listViewFiles.Items.Count == 0 || listViewFiles.SelectedItems.Count == 0)
                return;
            openForm(new EditURL());
        }
    }

    class ListViewItemComparer : IComparer
    {
        private int col;
        private SortOrder order;
        public ListViewItemComparer()
        {
            col = 0;
            order = SortOrder.Ascending;
        }
        public ListViewItemComparer(int column, SortOrder order)
        {
            col = column;
            this.order = order;
        }
        public int Compare(object x, object y)
        {
            int returnVal = -1;
            returnVal = String.Compare(((ListViewItem)x).SubItems[col].Tag.ToString(), ((ListViewItem)y).SubItems[col].Tag.ToString());
            if (order == SortOrder.Descending)
                returnVal *= -1;
            return returnVal;
        }
    }
}
