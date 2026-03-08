using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace XiahPackageLibrary
{
    public class XiahPackage
    {
        public List<XiahFile> FilesInPackage { get; set; }
        public string PackageName { get; set; }

        public XiahPackage()
        {
            FilesInPackage = new List<XiahFile>();
        }

        public void LoadFromFile(string path)
        {
            FileStream fileStream = new FileStream(path, FileMode.Open);
            FileInfo fInfo = new FileInfo(fileStream.Name);
            PackageName = fInfo.Name.Split('.')[0];
            byte[] buffer;
            try
            {
                int length = (int)fileStream.Length;  // get file length
                buffer = new byte[length];            // create buffer
                int count;                            // actual number of bytes read
                int sum = 0;                          // total number of bytes read

                // read until Read method returns 0 (end of the stream has been reached)
                while ((count = fileStream.Read(buffer, sum, length - sum)) > 0)
                    sum += count;  // sum is a buffer offset for next reading
            }
            finally
            {
                fileStream.Close();
            }

            Packet p = new Packet(buffer);

            int versio = p.ReadInt();
            int amount = p.ReadInt();

            for (int i = 0; i < amount; i++)
            {
                int id = p.ReadInt();
                XiahFileType type = (XiahFileType)p.ReadInt();
                int length = p.ReadInt();
                int address = p.ReadInt();

                byte[] filebuffer = p.ReadBytes(length, address);

                if (type == XiahFileType.Texture_TGA || type == XiahFileType.Picture)
                {
                    string Extension = ASCIIEncoding.ASCII.GetString(filebuffer, 0, 3);
                    if (Extension == "DDS")
                        type = XiahFileType.Texture_DDS;
                }

                XiahFile file = new XiahFile
                {
                    ID = id,
                    Type = type,
                    DataLength = length,
                    Data = filebuffer
                };

                FilesInPackage.Add(file);
            }
        }

        public void SaveToFile()
        {
            Packet file = new Packet(5);
            FileStream fileStream = new FileStream(string.Format("{0}.xpk", PackageName), FileMode.Create);

            file.WriteInt(1); // versio
            file.WriteInt(FilesInPackage.Count);

            int offset = FilesInPackage.Count * 16 + 8;
            foreach (XiahFile f in FilesInPackage)
            {
                file.WriteInt(f.ID);
                file.WriteInt((int)f.Type);
                file.WriteInt(f.DataLength);
                file.WriteInt(offset);
                offset += f.DataLength;
            }

            foreach (XiahFile f in FilesInPackage)
            {
                file.WriteArray(f.Data);
            }

            for (int i = 0; i < file.Length; i++)
                fileStream.WriteByte(file.GetBuffer()[i]);
            fileStream.Close();
        }

        public void ExportFiles(List<XiahFile> files, string path)
        {
            string realpath = Directory.CreateDirectory(path).Name;
            foreach (XiahFile f in files)
            {
                FileInfo file = new FileInfo(string.Format(@"{0}/{1}{2}", realpath, f.ID, GetFileExtensionByType(f.Type)));
                FileStream w = file.Create();
                for (int a = 0; a < f.Data.Length; a++)
                    w.WriteByte(f.Data[a]);
                w.Close();
            }
        }

        public string GetFileExtensionByType(XiahFileType type)
        {
            string extension = ".unknown";
            switch (type)
            {
                case XiahFileType.Picture:
                    extension = ".jpg";
                    break;

                case XiahFileType.Sound:
                    extension = ".mp3";
                    break;

                case XiahFileType.Texture_TGA:
                    extension = ".tga";
                    break;

                case XiahFileType.Texture_DDS:
                    extension = ".dds";
                    break;
            }

            return extension;
        }

        public List<XiahFile> ImportFiles(string path)
        {
            DirectoryInfo dInfo = new DirectoryInfo(path);
            
            FileInfo[] fInfos = dInfo.GetFiles();
            List<XiahFile> xFiles = fInfos.Select(x => new XiahFile
            {
                ID = Convert.ToInt32(x.Name.Split('.')[0]),
                Type = GetXiahType(x.Extension),
                DataLength = (int)x.Length,
                Data = File.ReadAllBytes(x.FullName)
            }
        ).ToList();

            return xFiles;
        }

        private XiahFileType GetXiahType(string extension)
        {
            XiahFileType fileType = XiahFileType.Unknown;
            string extLower = extension.ToLower();
            switch (extLower)
            {
                case ".jpg":
                case ".jpeg":
                    fileType = XiahFileType.Picture;
                    break;
                case ".mp3":
                    fileType = XiahFileType.Sound;
                    break;
                case ".tga":
                case ".dds":
                    fileType = XiahFileType.Texture_TGA;
                    break;
            }

            return fileType;
        }
    }
}
