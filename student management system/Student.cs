using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace student_management_system
{
    internal class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }

        public void AddStudent()
        {
            Console.WriteLine("Enter Student ID");
            ID = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Student Name.");
            Name = Console.ReadLine();
            Console.WriteLine("Enter Student Surname.");
            Surname = (Console.ReadLine());
            Console.WriteLine("Enter Student Date of Birth (YYYY-MM-DD).");
            DateOfBirth = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("Enter Student Email.");
            Email = Console.ReadLine();

            FileOperation fileOperation = new FileOperation();
            string lineData = $"{ID},{Name},{Surname},{DateOfBirth.ToString("yyyy-MM-dd")},{Email}";
            fileOperation.saveToFile(DomainType.Student, lineData);
        }

        public void ShowStudent()
        {
            if (File.Exists(FileOperation.StudentFilePath))
            {
                string[] lines = File.ReadAllLines(FileOperation.StudentFilePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 5)
                    {
                        Console.WriteLine($"ID: {parts[0]}, Name: {parts[1]}, Surname: {parts[2]}, Date of Birth: {parts[3]}, Email: {parts[4]}");
                    }
                }
            }
            else
            {
                Console.WriteLine("No student records found.");
            }
        }

    }
 
}
