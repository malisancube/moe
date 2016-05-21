using Aims.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Aims.Models
{
    public class Utility
    {
        public void createProjectFolder(String folderName) 
        {
            var folder = HttpContext.Current.Server.MapPath("~/Areas/ModProject/Static/" + folderName);
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            
        }

        public void createFile(String path, String fileName) 
        {
            String filePath = path+fileName;
            if (!File.Exists(filePath))
            {
                File.Create(filePath);
                TextWriter tw = new StreamWriter(filePath);
                tw.WriteLine("<Html><Head></Head><Body>This is a test Page</Body></Html>");
                tw.Close();
            }
            else if (File.Exists(path))
            {
                TextWriter tw = new StreamWriter(path);
                tw.WriteLine("The next line!");
                tw.Close();
            }
        }
    }
}