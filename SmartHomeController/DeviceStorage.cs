using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        private string filepath;

        public string FilePath
        {
            get { return filepath; }
            set { filepath = value; }
        }

        //constructor
        public DeviceStorage(string csv_filepath)
        {
            this.FilePath = csv_filepath;
        }

        //methods
        public bool FileExists()
        {
            return File.Exists(filepath);
        }
    }
}
