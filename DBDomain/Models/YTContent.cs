//Copyright(C) 2026 Estlib

//This program is free software: you can redistribute it and/or modify
//it under the terms of the GNU General Public License as published by
//the Free Software Foundation, either version 3 of the License, or
//(at your option) any later version.

//This program is distributed in the hope that it will be useful,
//but WITHOUT ANY WARRANTY; without even the implied warranty of
//MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//GNU General Public License for more details.

//You should have received a copy of the GNU General Public License
//along with this program.  If not, see <https://gnu.org>.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YTA.DBDomain.Models
{
    public enum MediaType
    {
        Video,Short,Post
    }
    public enum PrivacyType
    {
        Private,PublishAt,Unlisted,Public,Undefined
    }
    public class YTContent
    {
        // YTA-specific data
        [DisplayName("ID")]
        public Guid ID { get; set; } = Guid.NewGuid();
        [DisplayName("Entry version")]
        public int TableVersion { get; set; } = 3; //upd 4
        [DisplayName("When added")]
        public DateTime YTAHandleTime_CreatedAt { get; set; }
        [DisplayName("When changed")]
        public DateTime YTAHandleTime_ModifiedAt { get; set; }
        [DisplayName("When uploaded to YT")]
        public DateTime YTAHandleTime_PassedToYTAt { get; set; }
        [DisplayName("Media type")]
        public MediaType ThisMediaIs { get; set; }
        [DisplayName("Video file path")]
        public string LocalVideoPath { get; set; }
        [DisplayName("Thumbnail file path")]
        public string LocalImagePath { get; set; }

        // Things youtube api needs - V video S short P post
        [DisplayName("Video Title")]
        public string Title { get; set; }
        [DisplayName("Video Description")]
        public string Description { get; set; }
        [DisplayName("Video tags")]
        public string VideoTags { get; set; }
        [DisplayName("YT category ID")]
        public string CategoryID { get; set; }
        [DisplayName("Privacy setting on upload")]
        public PrivacyType Privacy { get; set; }
        [DisplayName("When uploaded")]
        public bool? publishAt { get; set; }
        [DisplayName("Is this for kids?")]
        public bool? SelfDeclaredMadeForKids { get; set; } = false;
        [DisplayName("Does it use AI?")]
        public bool? ContainsSyntheticMedia { get; set; } = false;
        [DisplayName("Is there product placement?")]
        public bool? HasPaidProductPlacement { get; set; } = false;
        //public bool? AllowEmbedding { get; set; } = true;
        //public bool? NotifySubscribers { get; set; } = true;


        // Things youtube api returns

        [DisplayName("Youtube video ID")]
        public string? VideoID { get; set; }

        // premorphed from returndata
        [DisplayName("Youtube link")]
        public string? VideoLink { get; set; }

        // optional lists
        [DisplayName("YT Playlist IDs")]
        public string? ListsIds { get; set; }
        [DisplayName("YT Playlist names")]
        public string? ListsNames { get; set; }
    }
}

