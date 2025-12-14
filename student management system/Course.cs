using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace student_management_system
{
    internal class Course
    {
        public int ID { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public int Hour { get; set; }

        public void AddCourse()
        {
            Console.WriteLine("Enter Course ID");
            ID = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Course Title.");
            Title = Console.ReadLine();
            Console.WriteLine("Enter Course Description.");
            Description = (Console.ReadLine());
            Console.WriteLine("Enter Course Hour.");
            Hour = Convert.ToInt32(Console.ReadLine());
            FileOperation fileOperation = new FileOperation();
            string lineData = $"{ID},{Title},{Description},{Hour}";
            fileOperation.saveToFile(DomainType.Course, lineData);
        }
        public void ShowCourse()
        {
            if (File.Exists(FileOperation.CourseFilePath))
            {
                string[] lines = File.ReadAllLines(FileOperation.CourseFilePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 4)
                    {
                        Console.WriteLine($"ID: {parts[0]}, Title: {parts[1]}, Description: {parts[2]}, Hour: {parts[3]}");
                    }
                }
            }
            else
            {
                Console.WriteLine("No course records found.");
            }
        }

    
    }
}
