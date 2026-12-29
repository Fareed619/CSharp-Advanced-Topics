using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serialization {
    public class FileService {

        // weather json or xml text 
        static public void StoreTextInFile(string filePath, string content) {

            File.WriteAllText(filePath, content);
        }

        static public string ReadTextFromFile(string filePath) {

            return File.ReadAllText(filePath);
        }

        static public bool DoesFileExist(string filePath) {

            return File.Exists(filePath);
        }


        // Binary files
        public static void SaveBytes(string filePath, byte[] data) {
            File.WriteAllBytes(filePath, data);
        }

        public static byte[] ReadBytes(string filePath) {

            return File.ReadAllBytes(filePath);
        }

    }
}
