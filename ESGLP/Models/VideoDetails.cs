using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESGLP.Models
{
    public class VideoDetails
    {

        public long Id { get; set; }
        public string Name { get; set; }
        public string VideoURL { get; set; }
        public string VideoPath { get; set; }
        public string Title { get; set; }
        public long VideoPlayCount { get; set; }
        public int Type { get; set; }

        public string ThumbnailUrl { get; set; }
        public string CategoryName { get; set; }
        public string VideoName { get; set; }


        public string DocumnetName { get; set; }
        public DateTime UPDATED_ON { get; set; }

        public int DomainId { get; set; }

    }
}