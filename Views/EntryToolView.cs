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
        private readonly ContentController _contentController = new ContentController();
        public EntryToolView()
        {
            InitializeComponent();
            SetupComboEnum();
        }
        //vars
        bool isSaveAllowed = true;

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

        private void tboxTitle_TextChanged(object sender, EventArgs e)
        {
            int count = tboxTitle.Text.Length;
            charCount.Text = count.ToString() + "/100";
            if (count > 100)
            {
                charCount.ForeColor = Color.Red;
            }
            else
            {
                charCount.ForeColor = Color.White;
            }
        }

        private void tboxDescription_TextChanged(object sender, EventArgs e)
        {
            int count = tboxDescription.Text.Length;
            descCount.Text = count.ToString() + "/5000";
            if (count > 5000)
            {
                descCount.ForeColor = Color.Red;
            }
            else
            {
                descCount.ForeColor = Color.White;
            }
        }

        private void tagsCount_TextChanged(object sender, EventArgs e)
        {
            //error, do not use
        }

        private void tboxTags_TextChanged(object sender, EventArgs e)
        {
            int count = tboxTags.Text.Length;
            tagsCount.Text = count.ToString() + "/500";
            if (count > 500)
            {
                tagsCount.ForeColor = Color.Red;
            }
            else
            {
                tagsCount.ForeColor = Color.White;
            }
        }

        private void btnAddEntry_Click(object sender, EventArgs e)
        {
            isSaveAllowed = true;
            //check for any other errors:
            if (tboxTags.Text.Length > 500)
            {
                isSaveAllowed = false;
            }

            if (tboxDescription.Text.Length > 5000)
            {
                isSaveAllowed = false;
            }

            if (tboxTitle.Text.Length > 100)
            {
                isSaveAllowed = false;
            }

            if (cboxMediaType.SelectedItem == null)
            {
                isSaveAllowed = false;
                labelSetMediaType.ForeColor = Color.Red;
            }
            else
            {
                labelSetMediaType.ForeColor = Color.White;
            }
            if (radioPrivate.Checked == false && radioPublic.Checked == false && radioUnlisted.Checked == false) 
            { 
                isSaveAllowed = false;
                radioPrivate.ForeColor = Color.Red;
                radioUnlisted.ForeColor = Color.Red;
                radioPublic.ForeColor = Color.Red;
            }
            else
            {
                radioPrivate.ForeColor = Color.White;
                radioUnlisted.ForeColor = Color.White;
                radioPublic.ForeColor = Color.White;
            }
            if (string.IsNullOrWhiteSpace(tboxVideopath.Text) || !File.Exists(tboxVideopath.Text))
            {
                isSaveAllowed = false;
                labelSelectVideoFile.ForeColor = Color.Red;
            }
            else
            {
                labelSelectVideoFile.ForeColor = Color.White;
            }
            if (string.IsNullOrWhiteSpace(tboxImagepath.Text)||!File.Exists(tboxImagepath.Text))
            {
                labelSelectThumbnailImage.ForeColor = Color.Orange;
            }
            else
            {
                labelSelectThumbnailImage.ForeColor = Color.White;
            }
            if (tboxTitle.Text.Length == 0 || string.IsNullOrWhiteSpace(tboxTitle.Text))
            {
                isSaveAllowed = false;
                labelTitle.ForeColor = Color.Red;
            }
            else
            {
                labelTitle.ForeColor = Color.White;
            }
            if (tboxTags.Text.Length == 0 || string.IsNullOrWhiteSpace(tboxTags.Text))
            {
                isSaveAllowed = false;
                labelTags.ForeColor = Color.Red;
            }
            else
            {
                labelTags.ForeColor = Color.White;
            }
            if (tboxDescription.Text.Length == 0 || string.IsNullOrWhiteSpace(tboxDescription.Text))
            {
                isSaveAllowed = false;
                labelDescription.ForeColor = Color.Red;
            }
            else
            {
                labelDescription.ForeColor = Color.White;
            }
            var resultCat = cboxCategory.SelectedItem;
            if (resultCat == null)
            {
                isSaveAllowed = false;
                labelCategory.ForeColor = Color.Red;
            }
            else
            {
                labelCategory.ForeColor = Color.White;
            }

            //block when errors are found
            if (isSaveAllowed == false)
            {
                string title = "Error";
                string message = $"Your entry data has errors.\nPlease check and try again.";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //if no error, save
            //thumbnail warning
            if (string.IsNullOrWhiteSpace(tboxImagepath.Text) || !File.Exists(tboxImagepath.Text))
            {
                DialogResult result = MessageBox.Show("While you can upload without a\nthumbnail, it is recommended\nto have a custom one anyway.\nCancel and add one?", "Thumbnail missing", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    return;
                }
            }

            //get lists
            List<YTPlaylist> lists = new List<YTPlaylist>();
            lists = FindSelectedLists(fboxPlaylists);
            //get privacy
            PrivacyType selected = PrivacyType.Undefined;
            if (radioPrivate.Checked) { selected = PrivacyType.Private; }
            else if (radioPublic.Checked) { selected = PrivacyType.Public; }
            else if (radioUnlisted.Checked) { selected = PrivacyType.Unlisted; }
            //form object
            YTContent entryData = new YTContent()
            {
                ThisMediaIs = (MediaType)cboxMediaType.SelectedItem,
                LocalVideoPath = tboxVideopath.Text,
                LocalImagePath = tboxImagepath.Text,

                Title = tboxTitle.Text,
                Description = tboxDescription.Text,
                VideoTags = tboxTags.Text,

                CategoryID = cboxCategory.SelectedValue.ToString(),
                Privacy = selected,

                SelfDeclaredMadeForKids = tickChild.Checked,
                ContainsSyntheticMedia = tickRobot.Checked,
                HasPaidProductPlacement = tickProduct.Checked,

                YTAHandleTime_ModifiedAt = DateTime.Now,
                YTAHandleTime_PassedToYTAt = dateTimePicker1.Value,

                ListsIds = string.Join(",", lists.Select(x => x.ListID)),
                ListsNames = string.Join(", ", lists.Select(x => x.ListName)),
            };
            newui_2 parentForm = (newui_2)this.FindForm();
            //what is view
            EEMode entryMode = parentForm.isEntryMode;
            if (entryMode == EEMode.Neither && parentForm._currentEntryID == null)
            {
                //create
                try
                {
                    entryData.YTAHandleTime_CreatedAt = DateTime.Now;
                    _contentController.Create(entryData);
                    MessageBox.Show
                        (
                            "Entry created.",
                            "Infos",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                }
                catch (Exception ex)
                {
                    MessageBox.Show
                        (
                            $"Error on create\n\n{ex.Message}",
                            "Infos",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    throw;
                }
            }
            parentForm.GetDataFromDB();
            //reset editor state

            //reload

        }

        private List<YTPlaylist> FindSelectedLists(FlowLayoutPanel uiElement)
        {
            List<YTPlaylist> listsVideoBelongsTo = new List<YTPlaylist>();
            foreach (Control cardlist in uiElement.Controls)
            {
                foreach (Control cardElement in cardlist.Controls)
                {
                    if (cardElement is CheckBox tick && tick.Checked && tick.Tag is YTPlaylist playlist)
                    {
                        listsVideoBelongsTo.Add(playlist);
                    }
                }
            }
            return listsVideoBelongsTo;
        }
        //getter
        internal string Get_tboxTagsText()
        {
            return tboxTags.Text;
        }

        internal string Get_tboxDescriptionText()
        {
            return tboxDescription.Text;
        }

        internal string Get_tboxTitleText()
        {
            return tboxTitle.Text;
        }

        internal bool Get_Radios()
        {
            return (radioPrivate.Checked == false && radioPublic.Checked == false && radioUnlisted.Checked == false);
        }

        internal bool Get_tboxVideopathText()
        {
            return string.IsNullOrEmpty(tboxVideopath.Text);
        }

        internal bool Get_tboxImagepathText()
        {
            return string.IsNullOrWhiteSpace(tboxImagepath.Text);
        }
    }
}
