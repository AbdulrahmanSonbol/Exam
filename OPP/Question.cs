using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP
{
    internal abstract class Question : ICloneable, IComparable<Question>
    {
        #region Attribute

        public string? Header { get; set; }

        public string? Body { get; set; }

        public decimal Mark { get; set; }

        public Answer? RightAnswer { get; set; }

        public Answer[]? Answers { get; set; }

        #endregion

        #region Default Constructor

        public Question()
        {
            this.Header = "Personal Information.";

            this.Body = "What’s your name?";

            this.Mark = 97.7m;

        }




        #endregion

        #region  Parameterized Constructor

        public Question(string header, string body, decimal mark)
        {
            this.Header = header;
            this.Body = body;
            this.Mark = mark;
        }

        public Question(string header, string body)  : this()
        {
            this.Header = header;
            this.Body = body;
 
        }

        public Question(string header) : this()
        {
            this.Header = header;
          
        }


        #endregion

        #region override ToString
        public override string ToString()
        {
            return $"Header of the question:\t {Header}\nBody of the question:\t {Body}\nMark:\t\t\t {Mark}\n";
        }


        #endregion

        #region ICloneable & IComparable

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public int CompareTo(Question other)
        {
            if (other == null) return 0;
            return this.Mark.CompareTo(other.Mark);
        }

        #endregion

        #region abstract methods

        public abstract void ShowQuestion();

        #endregion

    }
}
