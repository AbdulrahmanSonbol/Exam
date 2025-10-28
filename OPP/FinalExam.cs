using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP
{
    internal class FinalExam : Exam
    {

        #region Parameterized constructor

        public FinalExam(int time, int number) : base(time, number) 
        { 
        }

        #endregion

        #region Override methods
        public override void ShowExam()
        {
            Console.WriteLine("Final Exam\n");

            decimal totalMark = 0,
                studentMark = 0;

            if (Questions == null || Questions.Length == 0) Console.WriteLine("No questions available");
                
            
            foreach (var q in Questions)
            {
                if (q == null) continue; 

                q.ShowQuestion();

                Console.Write("Enter your answer: ");

                bool parsed = int.TryParse(Console.ReadLine(), out int answer);

                if (!parsed) Console.WriteLine("Invalid input treated as wrong answer.");
                
                else
                {
                    if (q.RightAnswer != null && answer == q.RightAnswer.AnswerId)
                    {
                        studentMark += q.Mark; 
                    }
                }

                totalMark += q.Mark; 

                
            }

            Console.WriteLine($"\nYour Total Grade: {studentMark} of {totalMark}\n");

        } 
        #endregion

    }
}
