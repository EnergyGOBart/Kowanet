using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using EnergyGO.Kowanet.Website.Models;
using EnergyGO.Kowanet.Website.Models.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace EnergyGO.Kowanet.Website.Controllers
{
    public class ResultsController : Controller
    {
        private StorageOptions _storageOptions;

        public const string WikiUrl = "https://energygo.blob.core.windows.net/kowanet/D3.2%20Wako%20Wiki/Wako%20Wiki%20met%20cover.pdf";

        public ResultsController(IOptions<StorageOptions> options)
        {
            _storageOptions = options.Value;
        }

        public IActionResult Index(string directory = "")
        {
            // An empty query string value (?directory=) binds to null.
            directory ??= "";

            var blobServiceClient = new BlobServiceClient(_storageOptions.ConnectionString);
            var blobContainerClient = blobServiceClient.GetBlobContainerClient(_storageOptions.ContainerName);

            var blobItems = blobContainerClient.GetBlobsByHierarchy(BlobTraits.None, BlobStates.None, delimiter: "/", prefix: directory);
            
            var dirItems = directory.TrimEnd('/').Split('/');

            var model = new FileBrowserViewModel()
            {
                ParentDirectory = string.Join('/', dirItems.Take(dirItems.Length - 1)),
                CurrentDirectory = directory,
                BlobItems = blobItems,
                ContainerUrl = blobContainerClient.Uri,
            };

            return View(model);
        }

        public IActionResult Wiki()
        {
            return Redirect(WikiUrl);
        }
    }
}