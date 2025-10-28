using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP
{
    internal class PracticalExam : Exam
    {
        #region Parameterized

        public PracticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        #endregion

        #region ShowExam

        public override void ShowExam()
        {
            Console.WriteLine("Practical Exam\n");

            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.WriteLine($"Enter your answer: ");
                Console.WriteLine($"Correct Answer: {q.RightAnswer.AnswerText}\n");
            }
        }

        #endregion


    }
}
