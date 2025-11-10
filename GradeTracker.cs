using CIS207.Input;
using System;
using static System.Net.Mime.MediaTypeNames;

namespace CIS207.Project8StudentGradeTracker
{
    public class GradeTracker
    {
        int gradeCount = 3;

        private Student[] students;




        public void CollectInput()
        {
            int studentCount = GetInput.AsInt("How many students?: ", 0, 100);
            students = new Student[studentCount];

            string inputName;
            double[] inputGrades;

            for (int i = 0; i < students.Length; i++)
            {
                inputName = GetInput.AsString("Enter student name: ");
                inputGrades = new double[gradeCount];

                GetGradeInputs(inputGrades);
                students[i] = new Student(inputName, inputGrades);
            }
        }

        private void GetGradeInputs(double[] tempArray)
        {
            for (int i = 0; i < gradeCount; i++)
            {
                tempArray[i] = GetInput.AsDouble($"Enter grade {i + 1}: ", 0, 100);
            }
        }

        public void PrintReport()
        {
            PrintHeader("Student Grade Averages");

            foreach (Student currentStudent in students)
            {
                PrintStudent(currentStudent);
            }

            PrintHeader("Top Student");
            PrintStudent(FindTopStudent());

            PrintHeader("Lowest Student");
            PrintStudent(FindLowestStudent());
        }


        private void PrintHeader(string text)
        {
            int totalWidth = 50;
            int padding = (totalWidth - text.Length - 2) / 2; // -2 for spaces around text
            string dashes = new string('-', Math.Max(0, padding));

            Console.Write($"{dashes} {text} {dashes}");

            // Add one dash if odd width difference
            if ((totalWidth - text.Length) % 2 != 0)
                Console.Write("-");

            Console.WriteLine();
        }

        private void PrintStudent(Student student)
        {
            Console.WriteLine($"{student.GetName()}{":",30} {student.GetAverage(),5:F2}");
        }

        public Student FindTopStudent()
        {
            Student result = new Student("", [0, 0, 0]);

            for (int i = 0; i < students.Length; i++)
            {
                double currentAverageGrade = students[i].GetAverage();
                if (currentAverageGrade > result.GetAverage())
                {
                    result = students[i];
                }
            }
            return result;
        }

        public Student FindLowestStudent()
        {
            Student result = students[0];

            for (int i = 0; i < students.Length; i++)
            {
                double currentAverageGrade = students[i].GetAverage();
                if (currentAverageGrade < result.GetAverage())
                {
                    result = students[i];
                }
            }
            return result;
        }
    }
}