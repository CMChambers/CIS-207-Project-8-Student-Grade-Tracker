
namespace CIS207.Project8StudentGradeTracker
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            GradeTracker gradeTracker = new GradeTracker();     // create grade tracker object
            gradeTracker.CollectInput();                        // collect the input for the grade tracker
            gradeTracker.PrintReport();                         // print the report of those inputs
        }

    }
}
