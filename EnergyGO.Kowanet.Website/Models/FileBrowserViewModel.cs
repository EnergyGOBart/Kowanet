using Azure.Storage.Blobs.Models;
using System;
using System.Collections.Generic;

namespace EnergyGO.Kowanet.Website.Models
{
    public class FileBrowserViewModel
    {
        public IEnumerable<BlobHierarchyItem> BlobItems { get; set; }
        public string CurrentDirectory { get; set; }
        public string ParentDirectory { get; set; }
        public Uri ContainerUrl { get; internal set; }
    }
}
