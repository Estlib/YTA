using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YTA
{
    public partial class EntryDetailForm : Form
    {
        public EntryDetailForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void OpenUrlOrPath(string pathOrUrl)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = pathOrUrl,
                UseShellExecute = true
            };

            Process.Start(startInfo);
        }
        private void OpenFolderAndSelectFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                MessageBox.Show("Path is empty.");
                return;
            }

            if (!File.Exists(filePath))
            {
                MessageBox.Show("File does not exist:\n\n" + filePath);
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = "/select,\"" + filePath + "\"",
                UseShellExecute = true
            });
        }

        private void btnOpenVideoFolder_Click(object sender, EventArgs e)
        {
            OpenFolderAndSelectFile(_entry.LocalVideoPath);
        }

        private void btnOpenThumbnailFolder_Click(object sender, EventArgs e)
        {
            OpenFolderAndSelectFile(_entry.LocalImagePath);
        }

        private void btnOpenYoutube_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_entry.VideoLink))
            {
                MessageBox.Show("This entry does not have a YouTube link yet.");
                return;
            }

            OpenUrlOrPath(_entry.VideoLink);
        }

        private void btnCopyYoutubeLink_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_entry.VideoLink))
            {
                MessageBox.Show("This entry does not have a YouTube link yet.");
                return;
            }

            Clipboard.SetText(_entry.VideoLink);

            MessageBox.Show("YouTube link copied.");
        }

        private void btnEditEntry_Click(object sender, EventArgs e)
        {
            EditRequested = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnDeleteEntry_Click(object sender, EventArgs e)
        {
            string message = "Delete this entry?\n\nThis cannot be undone.";

            if (!string.IsNullOrWhiteSpace(_entry.VideoID))
            {
                message =
                    "This entry has already been uploaded to YouTube.\n\n" +
                    "Deleting it here will only remove it from YTA. " +
                    "It will NOT delete the YouTube video.\n\n" +
                    "Delete this local YTA entry?";
            }

            DialogResult confirm = MessageBox.Show(
                message,
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            DeleteRequested = true;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
