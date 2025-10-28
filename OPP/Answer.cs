using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP
{
    internal class Answer
    {
        #region Attribute  
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        #endregion

        #region Parameterized constructor

        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }

        #endregion

        #region override ToString

        public override string ToString()
        {
            return $"{AnswerId}\n{AnswerText}";
        } 

        #endregion
    }
}
