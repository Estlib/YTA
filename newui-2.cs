using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using YTA.Controllers;
using YTA.DBDomain.Models;
using YTA.ViewComponents;
using YTA.Views;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace YTA
{
    /// <summary>
    /// used by mainform to know wether it is deleting an entry, editing an entry, its not in either mode, or no mode is selected.<br/><br/>
    /// neither is for create / details / other<br/>
    /// modeless means a single entry is not currently displayed and a mode is not needed
    /// </summary>
    public enum EEMode
    {
        Delete,
        Edit,
        Neither,
        Modeless
    }
    public struct LoadedAccount
    {
        
    }
    public partial class newui_2 : Form
    {
        //inject
        private readonly ContentController _contentController = new ContentController();
        private readonly YoutubeAPIController _youtubeAPIController = new YoutubeAPIController();
        private readonly PrefabController _prefabController = new PrefabController();

        //vars

        // // entryeditor
        public Guid? _currentEntryID = null; //is nullable as program doesnt load specific entry and itsid on load
        public EEMode isEntryMode = EEMode.Modeless;
        private EEMode isPrefabMode = EEMode.Modeless;
        // // views
        private string lastView = "";
        private readonly MainView _mainView = new MainView();
        private readonly EntryToolView _entryToolView = new EntryToolView();
        private readonly AllDataGridView _allDataGridView = new AllDataGridView();
        // // general
        private bool isYTAPIKeyPresent = false;


        //ctor
        public newui_2()
        {
            //code boot
            //- check if we have json
            isYTAPIKeyPresent = _youtubeAPIController.CheckJSON();

            //ui boot
            InitializeComponent();
            GetDataFromDB();

            //ui set
            //- enable or disable login menu option
            if (isYTAPIKeyPresent == false) { menuAccounts_YTLogin.Enabled = false; }
            else { menuAccounts_YTLogin.Enabled = true; }
        }

        //guielem

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void uploadImmediatelyToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newui_2_Load(object sender, EventArgs e)
        {
            PanelManager("onLoad");
            lastView = "onLoad";
        }

        private void menuProgram_MainView_Click(object sender, EventArgs e)
        {
            PanelManager("mainView");
        }

        private void menuProgram_Exit_Click(object sender, EventArgs e)
        {
            PanelManager("exitYTA");
        }

        private void menuProgram_OpLog_Click(object sender, EventArgs e)
        {
            PanelManager("notImplemented");
        }

        private void menuProgram_About_Click(object sender, EventArgs e)
        {
            PanelManager("notImplemented");
        }

        private void menuProgram_Help_Click(object sender, EventArgs e)
        {
            PanelManager("notImplemented");
        }

        /// <summary>
        /// Opens file diealog to look up api key on pc. sets corresponding value in the controller.<br/> Is used by <br/> 2 - Accounts> 1 - Select YouTube API Key|
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuAccounts_YTAPIKey_Click(object sender, EventArgs e)
        {
            using OpenFileDialog getJson = new OpenFileDialog();
            getJson.Title = "Locate your google app dev api key JSON";
            getJson.Filter = "JSON files|*.json";
            getJson.Multiselect = false;

            DialogResult result = getJson.ShowDialog();

            if (result == DialogResult.OK)
            {
                _youtubeAPIController.SetJSON(getJson.FileName);
            }
            else
            {
                string title = "Infos";
                string message = $"New JSON not set";
                var MBresultJSON = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            isYTAPIKeyPresent = _youtubeAPIController.CheckJSON();
            if (isYTAPIKeyPresent)
            {
                menuAccounts_YTLogin.Enabled = true;
            }
            else
            {
                menuAccounts_YTLogin.Enabled = false;
            }
            PanelManager(lastView); //reload last active view
        }

        private async void menuAccounts_YTLogin_Click(object sender, EventArgs e)
        {
            try
            {
                menuAccounts_YTLogin.Enabled = false;
                menuAccounts_YTLogin.Text = "Wait..";
                YouTubeService ytServ = await _youtubeAPIController.GetYouTubeServiceAsync();
                string title = "Infos";
                string message = "Login Succeeded";
                var result2 = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                YTLoggedUser channelInfo = await _youtubeAPIController.GetChannelDetails();
                _mainView.channelTitleBig.Text = channelInfo.ChannelName;
                _mainView.labelChannelName.Text = channelInfo.ChannelID;
                _mainView.subCount.Text = channelInfo.SubCount.ToString();
                _mainView.videoCount.Text = channelInfo.VideoCount.ToString();
                _mainView.channelViewCount.Text = channelInfo.ChannelViewCount.ToString();
                LoadChannelThumbnail(channelInfo.AvatarLink);
                await GetYTCategories();
                //await GetYTCategoriesPrefab();
                await GetUserLists();
                menuAccounts_YTLogin.Text = "Logged in";
                menuAccounts_YTLogOut.Enabled = true;
                //enable functions
                menuEntries.Enabled = true;
                menuPrefabs.Enabled = true;
                menuTicker.Enabled = true;
                //implement message into action log
            }
            catch (Exception ex)
            {

                string title = "Error";
                string message = $"Login failed, see exception:\n\n+{ex.ToString()}";
                var result2 = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                menuAccounts_YTLogin.Enabled = true;
                //disable functions
                menuEntries.Enabled = false;
                menuPrefabs.Enabled = false;
                menuTicker.Enabled = false;
                //implement message into action log
            }
            PanelManager(lastView);//reload last view
        }


        private async void menuAccounts_YTLogOut_Click(object sender, EventArgs e)
        {
            if (isEntryMode == EEMode.Modeless && isPrefabMode == EEMode.Modeless)
            {
                await YTLogOut_LogOutProcedure();
            }
            else
            {
                DialogResult buttonResult = MessageBox.Show
                    (
                        "An editor is open, do you want\nto go back and save your work?",
                        "Check work",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );
                if (buttonResult == DialogResult.No)
                {
                    isEntryMode = EEMode.Modeless;
                    isPrefabMode = EEMode.Modeless;
                    //DISCARD DATA
                    await YTLogOut_LogOutProcedure();
                }
                else
                {
                    if (isEntryMode != EEMode.Modeless)
                    {
                        PanelManager("newEntry");
                    }
                    else if (isPrefabMode != EEMode.Modeless)
                    {
                        PanelManager("newPrefab");
                    }
                }
            }
        }


        private void menuAccounts_QuickStats_Click(object sender, EventArgs e)
        {
            PanelManager("notImplemented");
        }

        private void menuAccounts_EraseCurrentOAuth_Click(object sender, EventArgs e)
        {
            PanelManager("notImplemented");
        }

        private void menuAccounts_InstagramAPIKey_Click(object sender, EventArgs e)
        {
            PanelManager("notImplemented");
        }

        private void menuAccounts_InstagramLogIn_Click(object sender, EventArgs e)
        {
            PanelManager("notImplemented");
        }

        private void menuAccounts_InstagramLogOut_Click(object sender, EventArgs e)
        {
            PanelManager("notImplemented");
        }

        private void menuPlugins_ManagePlugins_Click(object sender, EventArgs e)
        {
            PanelManager("notImplemented");
        }
        private void menuEntries_AddNewEntry_Click(object sender, EventArgs e)
        {
            PanelManager("newEntry");
            lastView = "newEntry";
        }

        //funcs
        private async Task GetUserLists()
        {
            try
            {
                List<YTPlaylist> myLists = await _youtubeAPIController.GetLists();
                _entryToolView.fboxPlaylists.Controls.Clear();
                using HttpClient client = new HttpClient();
                foreach (var list in myLists)
                {
                    using Stream stream = await client.GetStreamAsync(list.ListThumbLink);
                    using Image image = Image.FromStream(stream);
                    //rewrite card display

                    PlaylistSelector card = new PlaylistSelector();
                    card.tickPlaylist.Text = list.ListName;
                    card.labelVideoCount.Text = list.ListVideoCount + " video";
                    if (list.ListVideoCount > 1)
                    {
                        card.labelVideoCount.Text += "s";
                    }
                    card.BackgroundImage = new Bitmap(image);
                    card.BackgroundImageLayout = ImageLayout.Zoom;
                    //Control card = ListCard(list);
                    //Control card2 = ListCard(list);
                    _entryToolView.fboxPlaylists.Controls.Add(card);
                    //fboxLists_PF.Controls.Add(card2);
                }
            }
            catch (Exception ex)
            {
                string title = "Error";
                string message = $"idk wat de fuk wrong, lookie:\n\n{ex.Message}";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task GetYTCategories()
        {
            string myRegion = RegionInfo.CurrentRegion.TwoLetterISORegionName;
            List<YTCategory> categories = await _youtubeAPIController.GetCategories(myRegion);

            _entryToolView.cboxCategory.DisplayMember = "Name";
            _entryToolView.cboxCategory.ValueMember = "ID";
            _entryToolView.cboxCategory.DataSource = categories;
        }
        private async Task YTLogOut_LogOutProcedure()
        {
            await _youtubeAPIController.DiscardYoutubeOAuthToken();
            _mainView.channelTitleBig.Text = "none";
            _mainView.labelChannelName.Text = ".";
            _mainView.subCount.Text = "0";
            _mainView.videoCount.Text = "0";
            _mainView.channelViewCount.Text = "0";
            _mainView.pictureBoxYT.Image?.Dispose();
            _mainView.pictureBoxYT.Image = null;
            //CONFIMPL - selectors for message box and/or action log
            string title = "Warnings";
            string message = "You are logged out.";
            var result2 = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

            menuAccounts_YTLogin.Enabled = true;
            menuAccounts_YTLogin.Text = "Log In";
            menuAccounts_YTLogOut.Enabled = false;
            //disable functions
            menuEntries.Enabled = false;
            menuPrefabs.Enabled = false;
            menuTicker.Enabled = false;

            PanelManager("mainView");
        }
        private void PanelManager(string viewAction)
        {
            /*pseudo begin*/
            //do not chop this pseudocode up

            //panel start
            //-clear last
            //-reform

            //entry

            //whenselect
            //-setid
            //-unlockmenuitems
            //-loaddisplayertopanel(without buttons)
            //-mode other

            //whenedit
            //-lockmenuitems
            //-setid
            //-loadeditortopanel(save,cancel)
            //-mode edit

            //whendelete
            //-lockmenuitems
            //-setid
            //-loaddisplayertopanel(with delete button)
            //-mode edit

            //whenmake
            //-unsetid
            //-lockmenuitems
            //-loadeditortopanel(create,cancel)
            //-mode other

            //whenexit
            //-unlockmenuitems
            //-unsetid
            //-load-NEXTANY-view
            //-mode nomode

            /*pseudo end*/

            //panel start
            mainPanel.Controls.Clear();

            //panel decide view
            switch (viewAction)
            {
                //unimplemented
                case "newPrefab":
                case "selectEntry":
                case "editEntry":
                case "deleteEntry":
                //corresponding error
                case "notImplemented":
                    MessageBox.Show
                        (
                            "Function not implemented",
                            "Warnings",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    break;
                //IMPLEMENTATIONS GO HERE YE DINGUS

                //Exit
                case "exitYTA":
                    isEntryMode = CheckEmptyEditor();
                    //same for prefab
                    if (isEntryMode == EEMode.Modeless && isPrefabMode == EEMode.Modeless)
                    {
                        Application.Exit();
                    }
                    else
                    {
                        DialogResult buttonResult = MessageBox.Show
                            (
                                "An editor is open, do you want\nto go back and save your work?",
                                "Check work",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );
                        if (buttonResult == DialogResult.No)
                        {
                            Application.Exit();
                        }
                        else
                        {
                            PanelManager(lastView);
                        }
                    }
                    break;
                //Main view (same as onload)
                case "onLoad":
                case "mainView":
                    mainPanel.Controls.Add(_mainView);
                    break;
                //entry creating
                case "newEntry":
                    isEntryMode = EEMode.Neither;
                    mainPanel.Controls.Add(_entryToolView);
                    break;
                //data view
                case "dataView":
                    mainPanel.Controls.Add(_allDataGridView);
                    break;

                //implementation unknown
                default:
                    MessageBox.Show
                        (
                            "Function not recognised",
                            "Warnings",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Asterisk
                        );
                    break;
            }
        }

        private EEMode CheckEmptyEditor()
        {
            bool hasdata = false;
            //check if tboxTags.Text.Length > 0
            //check if tboxDescription.Text.Length > 0
            //check if tboxTitle.Text.Length > 0
            //check if radioPrivate.Checked == false && radioPublic.Checked == false && radioUnlisted.Checked == false
            //check if string.IsNullOrWhiteSpace(tboxVideopath.Text) == true
            //check if string.IsNullOrWhiteSpace(tboxImagepath.Text) == true
            //listIDs //listNames
            if (
                _entryToolView.Get_tboxTagsText().Length > 0 ||
                _entryToolView.Get_tboxDescriptionText().Length > 0 ||
                _entryToolView.Get_tboxTitleText().Length > 0 ||
                !_entryToolView.Get_Radios() ||
                !_entryToolView.Get_tboxVideopathText() ||
                !_entryToolView.Get_tboxImagepathText() 
                )
            {
                hasdata = true;
            }
            else
            {
                hasdata = false;
            }
            if (hasdata)
            {
                return EEMode.Neither;
            }
            else 
            {
                return EEMode.Modeless;
            }
        }

        private void LoadChannelThumbnail(string avatarLink)
        {
            if (string.IsNullOrWhiteSpace(avatarLink))
            {
                _mainView.pictureBoxYT.Image = null;
                return;
            }

            try
            {
                using HttpClient client = new HttpClient();
                byte[] imageBytes = client.GetByteArrayAsync(avatarLink).Result;
                using MemoryStream memoryStream = new MemoryStream(imageBytes);
                _mainView.pictureBoxYT.Image?.Dispose();
                _mainView.pictureBoxYT.Image = Image.FromStream(memoryStream);
            }
            catch
            {
                _mainView.pictureBoxYT.Image = null;
            }
        }

        private void fullDatagridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PanelManager("dataView");
            lastView = "dataView";
        }
        public void GetDataFromDB()
        {
            List<YTContent> entries = _contentController.GetAll();
            _allDataGridView.dataEntryDisplay.DataSource = null;
            _allDataGridView.dataEntryDisplay.DataSource = entries;
            string message = "";
            string title = "Infos";
            if (entries == null)
            {
                message = "Nothing was returned, is null";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (entries.Count < 1)
            {
                message = "No entries found.";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        public async void UploadEntryNow(object sender, EventArgs e)
        {
            YTContent? selected = _allDataGridView.dataEntryDisplay.CurrentRow?.DataBoundItem as YTContent;
            if (selected == null)
            {
                string title = "Infos";
                string message = $"Pick a thing, cant do thing without selecting a thing.";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // missing validation
            try
            {
                _allDataGridView.btnUploadNow.Enabled = false;
                _allDataGridView.btnUploadNow.Text = "Wait..";

                string videoID = await _youtubeAPIController.CreateContent(selected);
                selected.VideoID = videoID;
                selected.VideoLink = "https://www.youtube.com/watch?v=" + videoID;
                selected.YTAHandleTime_ModifiedAt = DateTime.Now;
                selected.YTAHandleTime_PassedToYTAt = DateTime.Now;
                _contentController.Update(selected);
                if (string.IsNullOrWhiteSpace(selected.LocalImagePath) == false)
                {
                    await _youtubeAPIController.ThumbnailUpload(videoID, selected.LocalImagePath);
                }
                string title = "Good";
                string message = $"Upload completed, link:\n\n{selected.VideoLink}";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                GetDataFromDB();

            }
            catch (Exception ex)
            {
                string title = "Error";
                string message = $"Upload failed, see why:\n\n{ex.Message}";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                _allDataGridView.btnUploadNow.Text = "Upload immediately";
                _allDataGridView.btnUploadNow.Enabled = true;
            }
        }
        public void DeleteEntryRow(object sender, EventArgs e)
        {
            YTContent? selected = _allDataGridView.dataEntryDisplay.CurrentRow?.DataBoundItem as YTContent;
            if (selected == null)
            {
                string title = "Infos";
                string message = $"Pick a thing, cant do thing without selecting a thing.";
                var result = MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _contentController.Delete(selected);
            GetDataFromDB();
        }

    }
}
