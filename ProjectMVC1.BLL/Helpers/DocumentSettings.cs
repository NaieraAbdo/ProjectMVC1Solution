using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMVC1.BLL.Helpers
{
    public static class DocumentSettings
    {
        public static string UploadFile(IFormFile file,string FolderName)
        {
            //5 Steps 
            //1. Get Located Folder Path 
            string FolderPath =Path.Combine(Directory.GetCurrentDirectory(),"wwwroot//Files", FolderName);
            
            //2.Get FileName & make it unique
            string FileName = $"{Guid.NewGuid()}{file.FileName}";
            
            //3. Get File Path [Folder File]
            string FilePath = Path.Combine(FolderPath,FileName);
            
            //4.Save File As Streams
            using var FS = new FileStream(FilePath,FileMode.Create);
            file.CopyTo(FS);

            //5 Return FileName
            return FileName;
        }

        public static void DeleteFile (string FileName,string FolderNAme)
        {
            //1.Get File Path
            string FilePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot//Files",FileName);

            //2.Check if Exist then Remove
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
        }
    }
}
