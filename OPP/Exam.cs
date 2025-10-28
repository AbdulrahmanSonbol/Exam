using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OPP
{
    internal abstract class Exam 

    {
        #region Attribute

        public decimal TimeOfExam { get; set; }

        public int NumberOfQuestions { get; set; }

        public Question[] Questions { get; set; }

        #endregion

        #region Default Constructor

        public Exam()
        {
            this.TimeOfExam = 3;

            this.NumberOfQuestions = 70;

        }


        #endregion

        #region  Parameterized Constructor

        public Exam (decimal timeofexam, int numberofquestion)
        {
            this.TimeOfExam = timeofexam;

            this.NumberOfQuestions = numberofquestion;

            this.Questions = new Question[numberofquestion];

        }

        public Exam (decimal timeofexam) : this()
        {
            this.TimeOfExam = timeofexam;

        }

        #endregion

        #region override ToString
        public override string ToString()
        {
            return $"Time of exam:\t {TimeOfExam}\nNumber of questions:\t {NumberOfQuestions}\n";
        }


        #endregion

        #region abstract methods

        public abstract void ShowExam(); 

        #endregion

    }
}
