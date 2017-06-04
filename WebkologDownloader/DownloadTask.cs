using System;
using System.Net;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;

namespace WebkologDownloader
{
    class DownloadTask
    {
        public string Url { get; private set; }
        public string FileName { get; private set; }
        public string TargetDirectory { get; private set; }
        public WebClient WebClient { get; private set; }
        public ListViewItem ListItem { get; set; }
        public long TotalBytesToReceive { get; private set; }
        public long BytesReceived { get; private set; }
        public DownloadStatus Status { get; set; }

        public enum DownloadStatus { Waiting, Downloading, Paused, Stopped, Completed, Error }

        public DownloadTask(string url, string fileName, string targetDirectory, ListViewItem listItem)
        {
            Url = url;
            FileName = fileName;
            TargetDirectory = targetDirectory;
            ListItem = listItem;
            Status = DownloadStatus.Waiting;
            WebClient = new WebClient();
            WebClient.DownloadProgressChanged += WebClient_DownloadProgressChanged;
            WebClient.DownloadFileCompleted += WebClient_DownloadFileCompleted;
        }

        public void StartDownload()
        {
            if (Status == DownloadStatus.Waiting || Status == DownloadStatus.Stopped || Status == DownloadStatus.Error || Status == DownloadStatus.Paused)
            {
                string fullPath = Path.Combine(TargetDirectory, FileName);
                if (!Directory.Exists(TargetDirectory))
                    Directory.CreateDirectory(TargetDirectory);
                try
                {
                    UpdateListViewItemStatus(DownloadStatus.Downloading);
                    UpdateListViewItemProgress(0, "N/A", "N/A");
                    Status = DownloadStatus.Downloading;
                    WebClient.DownloadFileAsync(new Uri(Url), fullPath);
                }
                catch (Exception ex)
                {
                    UpdateListViewItemStatus(DownloadStatus.Error, "Error: " + ex.Message);
                    Status = DownloadStatus.Error;
                }
            }
        }

        public void PauseDownload()
        {
            if (WebClient.IsBusy && Status == DownloadStatus.Downloading)
            {
                WebClient.CancelAsync();
                UpdateListViewItemStatus(DownloadStatus.Paused, "Paused");
                Status = DownloadStatus.Paused;
            }
        }

        public void StopDownload()
        {
            if (WebClient.IsBusy)
            {
                WebClient.CancelAsync();
                UpdateListViewItemStatus(DownloadStatus.Stopped, "Stopped");
                Status = DownloadStatus.Stopped;
            }
        }

        private void WebClient_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            BytesReceived = e.BytesReceived;
            TotalBytesToReceive = e.TotalBytesToReceive;
            string size = FormatBytes(e.BytesReceived) + " / " + FormatBytes(e.TotalBytesToReceive);
            string transferRate = FormatBytes(((WebClient)sender).BaseAddress.Length > 0 ? e.BytesReceived / ((WebClient)sender).BaseAddress.Length / 1000 : 0) + "/s";
            string timeLeft = "Calculating...";
            UpdateListViewItemProgress(e.ProgressPercentage, size, timeLeft, transferRate);
        }

        private void WebClient_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
        {
            if (e.Cancelled) { }
            else if (e.Error != null)
            {
                UpdateListViewItemStatus(DownloadStatus.Error, "Error: " + e.Error.Message);
                Status = DownloadStatus.Error;
            }
            else
            {
                UpdateListViewItemStatus(DownloadStatus.Completed, "Completed");
                UpdateListViewItemProgress(100, FormatBytes(TotalBytesToReceive) + " / " + FormatBytes(TotalBytesToReceive), "0s", "N/A");
                Status = DownloadStatus.Completed;
            }
        }

        private void UpdateListViewItemStatus(DownloadStatus status, string statusText = null)
        {
            if (ListItem != null && ListItem.ListView != null && ListItem.ListView.InvokeRequired)
                ListItem.ListView.Invoke((MethodInvoker)delegate { ListItem.SubItems[3].Text = statusText ?? status.ToString(); });
            else if (ListItem != null && ListItem.SubItems.Count > 3)
                ListItem.SubItems[3].Text = statusText ?? status.ToString();
        }

        private void UpdateListViewItemProgress(int percentage, string size, string timeLeft, string transferRate = "0%")
        {
            if (ListItem != null && ListItem.ListView != null && ListItem.ListView.InvokeRequired)
            {
                ListItem.ListView.Invoke((MethodInvoker)delegate
                {
                    if (ListItem.SubItems.Count > 2) ListItem.SubItems[2].Text = size;
                    if (ListItem.SubItems.Count > 4) ListItem.SubItems[4].Text = timeLeft;
                    if (ListItem.SubItems.Count > 5) ListItem.SubItems[5].Text = transferRate;
                });
            }
            else if (ListItem != null)
            {
                if (ListItem.SubItems.Count > 2) ListItem.SubItems[2].Text = size;
                if (ListItem.SubItems.Count > 4) ListItem.SubItems[4].Text = timeLeft;
                if (ListItem.SubItems.Count > 5) ListItem.SubItems[5].Text = transferRate;
            }
        }

        private string FormatBytes(long bytes)
        {
            string[] Suffix = { "B", "KB", "MB", "GB", "TB" };
            int i;
            double dblSBytes = bytes;
            for (i = 0; i < Suffix.Length && bytes >= 1024; i++, bytes /= 1024)
                dblSBytes = bytes / 1024.0;
            return string.Format("{0:0.##} {1}", dblSBytes, Suffix[i]);
        }

    }
}
