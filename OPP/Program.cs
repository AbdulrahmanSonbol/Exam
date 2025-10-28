namespace OPP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exam - OOP 
            
            Subject sub = new Subject(1, "Personal Information.");

            FinalExam exam = new FinalExam(70,3);

            exam.Questions = new Question[3];

            #region Q1

            exam.Questions[0] = new TrueFalseQuestion("Q1", "Is Ali Maaloul the best professional in the history of Al Ahly and the Egyptian league?", 1)
            {
                RightAnswer = new Answer(1, "True")
            };

         
            #endregion

            #region Q2

            Answer[] mcq1Answers =
            {
                new Answer(1, "20"),
                new Answer(2, "21"),
                new Answer(3, "22")
            };

            exam.Questions[1] = new MCQQuestion("Q2", "How old are you?", 1, mcq1Answers, mcq1Answers[1]);

            #endregion

            #region Q3

            Answer[] mcq2Answers =
               {
                new Answer(1, "Ali Maaloul"),
                new Answer(2, "Lionel Messi"),
                new Answer(3, "Cristiano Ronaldo")
            };

            exam.Questions[2] = new MCQQuestion("Q3", "Who is your favorite player?",1 , mcq2Answers, mcq2Answers[0]);
          
            #endregion

            sub.CreateExam(exam);

            
            sub.Exam.ShowExam();


            #endregion


        }
    }
}
