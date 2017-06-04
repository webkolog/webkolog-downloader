using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WebkologDownloader
{
    class UrlOperations
    {
        public bool IsUrlValid(string url)
        {
            string pattern = @"^(http|https|ftp|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            return reg.IsMatch(url);
        }

        public string getFileName(string url)
        {
            string[] parts = url.Split(new string[] { "/" }, StringSplitOptions.None);
            return parts[parts.Length - 1];
        }

        public string getExtension(string fileName)
        {
            string[] parts = fileName.Split(new string[] { "." }, StringSplitOptions.None);
            string extension = parts.Length > 1 ? parts[parts.Length - 1] : "";
            string chars = "#?&;,()[]";
            foreach (char chr in chars)
                extension = extension.Contains(chr) ? extension.Split(chr)[0] : extension;
            return extension;
        }

        public List<string> ExtractUrlsFromString(string text)
        {
            string pattern = @"(https?|ftp)://[a-zA-Z0-9.-]+(?::[0-9]+)?(?:/[a-zA-Z0-9_.~!*'()-]+)*(?:\?[a-zA-Z0-9_.~!*'()&;=%+-]+)?(?:#[a-zA-Z0-9_.~!*'()&=%+-]+)?";
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);
            MatchCollection matches = regex.Matches(text);
            List<string> foundUrls = new List<string>();
            foreach (Match match in matches) { foundUrls.Add(match.Value); }
            return foundUrls;
        }

        public void AddItemToListViewUniqueByTag(ListView listView, ListViewItem newItem)
        {
            DownloadTask newDownloadTask = newItem.Tag as DownloadTask;
            if (newDownloadTask == null)
            {
                listView.Items.Add(newItem);
                return;
            }

            foreach (ListViewItem existingItem in listView.Items)
            {
                DownloadTask existingDownloadTask = existingItem.Tag as DownloadTask;
                if (existingDownloadTask != null && existingDownloadTask.Url.Equals(newDownloadTask.Url, StringComparison.OrdinalIgnoreCase))
                    return;
            }
            listView.Items.Add(newItem);
        }
    }
}
