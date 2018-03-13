using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EnergyGO.Kowanet.Website.Models.Options
{
    public class SparkPostOptions
    {
        public string Server { get; set; }
        public int Port { get; set; }
        public string User { get; set; }
        public string Key { get; set; }
        public string Recipient { get; set; }
    }
}
