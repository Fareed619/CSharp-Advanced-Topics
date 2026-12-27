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

    }
}
