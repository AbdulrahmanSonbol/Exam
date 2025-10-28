using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP
{
    internal class Subject
    {
        #region Attribute 

        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Exam Exam { get; set; }

        #endregion

        #region Para const

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        #endregion

        #region CreateExam

        public void CreateExam(Exam exam)
        {
            Exam = exam;
        }

        #endregion

    }
}
