using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TestNAVBAR.Models
{
    public class FileModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContentType { get; set; }
        public byte[] Data { get; set; }
        public int EmployerId { get; set; } // Add employer ID to the model
    }
}
