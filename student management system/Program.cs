using System.Runtime.InteropServices;

namespace student_management_system
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            Course course = new Course();
            Student student2 = new Student();
            Course course2 = new Course();
            int choice = 6;
            do
            {
                showMenu();
                Console.WriteLine("Seçiminizi daxil edin (1-6): ");
                choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        student.AddStudent();
                        break;

                        case 2:
                            student2.ShowStudent();
                        break;

                    case 3:
                        course.AddCourse();
                        break;

                        case 4:
                            course2.ShowCourse();
                        break;

                    default:
                        break;
                }
            } while (choice != 6);

        }
        static void showMenu()
        {

            Console.WriteLine("Menu:");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Show student");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. Show Course");
            Console.WriteLine("5. Enrollment Student to Course");
            Console.WriteLine("6. Exit");
        }


    }
}

