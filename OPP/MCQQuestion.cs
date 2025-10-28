using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP
{
    internal class MCQQuestion : Question
    {

        #region Para const

        public MCQQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
          : base(header, body, mark)
        {
            this.Answers = answers;
            this.RightAnswer = rightAnswer;
        }

        #endregion

        #region override

        public override void ShowQuestion()
        {
            Console.WriteLine($"{Header} {Body} (Mark: {Mark})\n");

            for (int i = 0; i < Answers.Length; i++)
            {
                Console.WriteLine($"{Answers[i].AnswerId}: {Answers[i].AnswerText}\n");
            }

        }

        #endregion


    }
}
