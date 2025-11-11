// the student class.  has name and grades.  has methods to return name and average of grades.

namespace CIS207.Project8StudentGradeTracker
{
    public class Student
    {
        private string Name                                 // the student name
        { get; }
        private double[] Grades                             // the student grades array
        { get; }

        public Student(string name, double[] grades)        // constructor
        {
            Name = name;
            Grades = grades;
        }

        public string GetName()                             // returns the name
        { return Name; }

        public double GetAverage()                          // returns the average of the grades array entries
        {
            double count = Grades.Length;                   // set the count from the number of entries in the grades aray
            double sum = 0;                                 // initialize sum, the accumulator
            for (int i = 0; i < Grades.Length; i++)         // loop through each grade entry
            {
                sum += Grades[i];                           // add its value to sum
            }

            return (sum / count);                           // return the sum of the entries divided by the number of entries
        }
    }
}
