using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace student_management_system
{
    internal class FileOperation
    {
        public static string directoryPath = "C:\\Users\\alivakh\\Desktop\\WareHouse\\student";
        public static string StudentFilePath = Path.Combine(directoryPath, "students.txt");
        public static string CourseFilePath = Path.Combine(directoryPath, "course.txt");
        public void saveToFile(DomainType domainType, string lineDate)
        {
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            if (domainType == DomainType.Course)
            {
                using (StreamWriter sw = new StreamWriter(CourseFilePath, true))
                {
                    sw.WriteLine(lineDate);
                }
                return;
            }
            else if (domainType == DomainType.Student)
            {
                using (StreamWriter sw = new StreamWriter(StudentFilePath, true))
                {
                    sw.WriteLine(lineDate);
                }
                return;
            }
        }
    }
}