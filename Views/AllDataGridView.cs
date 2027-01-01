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
using YTA.DBDomain.Models;

namespace YTA.Views
{
    public partial class AllDataGridView : UserControl
    {
        public AllDataGridView()
        {
            InitializeComponent();
        }

        private void btnUploadNow_Click(object sender, EventArgs e)
        {
            newui_2 parentForm = (newui_2)this.FindForm();
            parentForm.UploadEntryNow(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            newui_2 parentForm = (newui_2)this.FindForm();
            parentForm.DeleteEntryRow(sender, e);
        }

        private void btnOpenLink_Click(object sender, EventArgs e)
        {
            YTContent? selected = dataEntryDisplay.CurrentRow?.DataBoundItem as YTContent;
            if (selected == null)
            {
                string title = "Infos";
                string message = $"Pick a thing, cant do thing without selecting a thing.";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(selected.VideoLink))
            {
                MessageBox.Show("This entry does not have a YouTube link yet.");
                return;
            }

            OpenUrlOrPath(selected.VideoLink);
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

        private void btnCopyLink_Click(object sender, EventArgs e)
        {

            YTContent? selected = dataEntryDisplay.CurrentRow?.DataBoundItem as YTContent;
            if (selected == null)
            {
                string title = "Infos";
                string message = $"Pick a thing, cant do thing without selecting a thing.";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(selected.VideoLink))
            {
                MessageBox.Show("This entry does not have a YouTube link yet.\nUpload it to get one.");
                return;
            }

            Clipboard.SetText(selected.VideoLink);

            MessageBox.Show("YouTube link copied.");
        }
    }
}
