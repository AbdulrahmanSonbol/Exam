using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP
{
    internal class TrueFalseQuestion : Question
    {

        #region Para const

        public TrueFalseQuestion(string header, string body, int mark)
            : base(header, body, mark)
        {
            Answers = new Answer[]
           {
                new Answer(1, "True"),
                new Answer(0, "False")
           };
        }

        #endregion

        #region override meth

        public override void ShowQuestion()
        {
            Console.WriteLine($"\n{Header}: {Body} (Mark: {Mark})\n\n1: True\n\n2: False\n\n");
        }


        #endregion


    }
}
