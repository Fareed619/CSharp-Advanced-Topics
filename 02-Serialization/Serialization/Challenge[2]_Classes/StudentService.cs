using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Serialization.Challenge_2__Classes {
    public class StudentService {

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions {
            WriteIndented = true
        };


        // JSON Serialize & Deserialize 
        static public string SerializeStudentsToJSON(List<Student> students, string filePath) {

            string json = JsonSerializer.Serialize(students, JsonOptions);

            File.WriteAllText(filePath, json);

            return json;
        }

        static public List<Student> DeserializeStudentsFromJSON(string filePath) {

            string json = File.ReadAllText(filePath);    

            List<Student> students = JsonSerializer.Deserialize<List<Student>>(json, JsonOptions);

            if (students != null) {
                return students;
            }

            return null;

        }



        // XML Serialize & Deserialize 
        static public void SerializeStudentsToXML(List<Student> students, string filePath) {

            XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));

            using (StreamWriter writer = new StreamWriter(filePath)) {

                serializer.Serialize(writer, students);
            }
        }

        static public List<Student> DeSerializeStudentsFromXML(string filePath) {

            XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));

            using (StreamReader reader = new StreamReader(filePath)) {

                return (List<Student>)serializer.Deserialize(reader);
            }

        }




        // Binary Serialize & Deserialize 
        public static void SerializeStudentsToBinary(List<Student> students, string filePath) {

            using (FileStream stream = new FileStream(filePath, FileMode.Create))

            using (BinaryWriter writer = new BinaryWriter(stream)) {
                writer.Write(students.Count);

                foreach (Student student in students) {
                    writer.Write(student.Id);
                    writer.Write(student.Name);
                    writer.Write(student.Grade);
                }
            }
        }

        public static List<Student> DeserializeStudentsFromBinary(string filePath) {
            List<Student> students = new List<Student>();

            using (FileStream stream = new FileStream(filePath, FileMode.Open))

            using (BinaryReader reader = new BinaryReader(stream)) {

                int count = reader.ReadInt32();

                for (int i = 0; i < count; i++) {

                    Student student = new Student {
                        Id = reader.ReadInt32(),
                        Name = reader.ReadString(),
                        Grade = reader.ReadDecimal()
                    };

                    students.Add(student);
                }
            }

            return students;
        }







        static public void PrintStudents(List<Student> students) {


            foreach (Student s in students) {

                if (s == null) {
                    Console.WriteLine($"Student is null");
                    return;
                }


                Console.WriteLine($"Student {s.Id}");
                Console.WriteLine($"Name: {s.Name}, Grade: {s.Grade}");

            }

            Console.WriteLine("\n");

        }
    }
}
