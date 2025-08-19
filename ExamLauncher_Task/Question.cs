using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamLauncher_Task
{
    enum QType {TrueOrFalse=1,ChooseOne=2,ChooseMultiple=3,EsseyQuestion=4}
    internal abstract class Question
    {
        protected Question(string qLevel, QType qHeader, string qBody, int qMark)
        {
            QLevel = qLevel;
            QHeader = qHeader;
            QBody = qBody;
            QMark = qMark;
        }

        public string QLevel { get; set; }
        public QType QHeader { get; set; }
        public string QBody { get; set; }
        public int QMark { get; set; }
        public abstract bool CheckAnswers(string answer);
        public abstract string GetCorrectAnswer();
        public abstract string GetChoices();
        public string PrintQuestionWithoutSolution()

        {
             string question = $"QLevel: {QLevel}, Question Mark : {QMark}\n{QBody}\n{GetChoices()}";
            return question;
}


}
    enum QAnswer {True,False }
    internal class TrueOrFalse : Question
    {
        public TrueOrFalse(string qLevel, QType qHeader, string qBody, int qMark,QAnswer qAnswer) : base(qLevel, qHeader, qBody, qMark)
        {
            QuestionAnswer = qAnswer;
        }
        public QAnswer QuestionAnswer { get; set; }

        public override bool CheckAnswers(string answer)=>QuestionAnswer.ToString().Contains(answer, StringComparison.OrdinalIgnoreCase);

        public override string GetChoices() =>"";
        

        public override string GetCorrectAnswer() => "The correct answer is : "+ QuestionAnswer.ToString();

        
    }
    internal class ChooseOneQuestion : Question
    {
        public string?[] QAnswers;
        public string? QAnswer { get; set; }
        public ChooseOneQuestion(string qLevel, QType qHeader, string qBody, int qMark, string?[] qanswers,string? qanswer) : base(qLevel, qHeader, qBody, qMark)
        {
            QAnswers = qanswers;
            QAnswer = qanswer;
        }
        public override string GetCorrectAnswer()
        {
            
            return $" The Correct answer is : {QAnswer}"; 
        }

        public override bool CheckAnswers(string answer)=> QAnswer==answer;

        public override string GetChoices()
        {
            string allChoices = "";
            for (int i = 0; i < QAnswers.Length; i++)
            {
                allChoices += $"{i + 1}-{QAnswers[i]} \n";
            }
            return allChoices;


        }

        
    }
    internal class MultipleChoiceQuestion : Question
    {
        public string[] QAnswers;
        public int FirstChoice { get; set; }
        public int SecondChoice { get; set; }

        public MultipleChoiceQuestion(string qLevel, QType qHeader, string qBody, int qMark, string[] qanswers,int firstchoice,int secondchoice ) : base(qLevel, qHeader, qBody, qMark)
        {
            QAnswers=qanswers;
            FirstChoice=firstchoice;
            SecondChoice=secondchoice;
        }
        public override string GetCorrectAnswer()
        {
           return $"The Correct Choices are :" + FirstChoice.ToString() + "," + SecondChoice.ToString();
        }

        public override bool CheckAnswers(string answer)
        {
            if(string.IsNullOrWhiteSpace(answer))
                return false;
            string[] choices = answer.Split(",");
            if(choices.Length!=2)
                return false;
            if (choices[0] == FirstChoice.ToString()&& choices[1] == SecondChoice.ToString())
                return true;
            else return false;
        }

        public override string GetChoices()
        {
            string allChoices = "";
            for (int i = 0; i < QAnswers.Length; i++)
            {
                allChoices += $"{i + 1}-{QAnswers[i]} \n";
            }
            return allChoices;
        }

       
    }
    internal class EassyQuestion : Question
    {
        public string? QAnswer { get; set; }
        public EassyQuestion(string qLevel, QType qHeader, string qBody, int qMark,string qanswer) : base(qLevel, qHeader, qBody, qMark)
        {
            QAnswer = qanswer;
        }
        public override string GetCorrectAnswer() =>"The Correct answer is :"+QAnswer;

        public override bool CheckAnswers(string answer)
        {
            if (string.IsNullOrWhiteSpace(answer))
                return false;

            // نحول النصوص لحروف صغيرة ونقسمها كلمات
            var modelWords = QAnswer.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var studentWords = answer.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // نحسب الكلمات المشتركة
            int common = studentWords.Intersect(modelWords).Count();

            // نسبة التشابه = عدد الكلمات المشتركة ÷ كلمات الإجابة النموذجية
            double similarity = (double)common / modelWords.Length;

            return similarity >= 0.7; // لو ≥ 70% نعتبره صح
        
        }
        
        public override string GetChoices()
        {
            return "";
        }
    }
}
