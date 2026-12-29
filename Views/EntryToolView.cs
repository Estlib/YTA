using FFMpegCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using YTA.Controllers;
using YTA.DBDomain.Models;

namespace YTA.Views
{
    public partial class EntryToolView : UserControl
    {
        public EntryToolView()
        {
            InitializeComponent();
            SetupComboEnum();
        }
        //ui code
        private void cboxMediaType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((MediaType)cboxMediaType.SelectedItem == MediaType.Post)
            {
                string title = "Infos";
                string message = $"Scheduling a youtube community post is not supported at this time.";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboxMediaType.SelectedItem = MediaType.Video;
            }
        }

        private async void btnFileBrowser_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Select video file";
            dialog.Filter = "Video files|*.mp4;*.mov;*.avi;*.mkv;*.webm|All files|*.*";
            dialog.Multiselect = false;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                double duration = DurationCheck(dialog.FileName);
                if (duration < 61 && (MediaType)cboxMediaType.SelectedItem != MediaType.Short)
                {
                    string title = "Infos";
                    string message = $"Setting entry type to Short, as video is too short for a normal upload.";
                    var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cboxMediaType.SelectedItem = MediaType.Short;
                }
                if (duration > 60 && (MediaType)cboxMediaType.SelectedItem != MediaType.Video)
                {
                    string title = "Infos";
                    string message = $"Setting entry type to Video, as video is too long for a short.";
                    var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cboxMediaType.SelectedItem = MediaType.Video;
                }

                tboxVideopath.Text = dialog.FileName;
                var thumbnail = await Task.Run(() => ShellThumbnail.GetThumbnail(dialog.FileName));
                btnFileBrowser.BackgroundImage = thumbnail;
                btnFileBrowser.BackgroundImageLayout = ImageLayout.Zoom;
            }
        }
        private async void btnImageBrowser_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Select image/thumbnail file";
            dialog.Filter = "Image files|*.jpg;*.jpeg;*.png;*.webp|All files|*.*";
            dialog.Multiselect = false;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                tboxImagepath.Text = dialog.FileName;
                var thumbnail = await Task.Run(() => ShellThumbnail.GetThumbnail(dialog.FileName));
                btnImageBrowser.BackgroundImage = thumbnail;
                btnImageBrowser.BackgroundImageLayout = ImageLayout.Zoom;
            }
        }

        //painters
        private void btnFileBrowser_Paint(object sender, PaintEventArgs e)
        {
            //define box
            Rectangle rectangle = new Rectangle(45, 30, 70, 30);
            //color the box
            using SolidBrush fill = new SolidBrush(Color.FromArgb(153, 255, 255, 255));
            //use it
            e.Graphics.FillRectangle(fill, rectangle);
        }

        private void btnImageBrowser_Paint(object sender, PaintEventArgs e)
        {
            //define box
            Rectangle rectangle = new Rectangle(45, 30, 70, 30);
            //color the box
            using SolidBrush fill = new SolidBrush(Color.FromArgb(153, 255, 255, 255));
            //use it
            e.Graphics.FillRectangle(fill, rectangle);
        }

        //form helpers
        private double DurationCheck(string fileName)
        {
            IMediaAnalysis mediaInfo = FFProbe.Analyse(fileName);
            return (double)mediaInfo.Duration.TotalSeconds;
        }
        private void SetupComboEnum()
        {
            cboxMediaType.DataSource = Enum.GetValues(typeof(MediaType));
        }

    }
}
