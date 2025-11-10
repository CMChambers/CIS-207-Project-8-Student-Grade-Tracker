using CIS207.Project8StudentGradeTracker;

namespace CIS207.Project8StudentGradeTracker
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            GradeTracker gradeTracker = new GradeTracker();
            gradeTracker.CollectInput();
            gradeTracker.PrintReport();
            //gradeTracker.FindTopStudent();
            //gradeTracker.FindLowestStudent();

        }

    }
}
