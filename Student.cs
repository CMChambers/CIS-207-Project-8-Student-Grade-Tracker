using System;

namespace CIS207.Project8StudentGradeTracker
{
    public class Student
    {
        private string Name { get; }
        private double[] Grades { get; }

        public Student(string name, double[] grades)
        {
            Name = name;
            Grades = grades;
        }

        public string GetName() { return Name; }

        public double GetAverage()
        {
            double count = Grades.Length;
            double sum = 0;
            for (int i = 0; i < Grades.Length; i++)
            {
                sum += Grades[i];
            }

            return (sum / count);
        }
    }
}
