using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ExamLauncher_Task
{
    internal class Exam
    {
        public void ShowExam(QuestionList questions)
        {
            if (questions.examTF != 0 || questions.examSC != 0 || questions.examMC != 0 || questions.examEssay != 0)
            {

                Console.WriteLine("\n=== Student Mode : Start Exam ===");
                int score = 0;

                Random rnd = new Random();
                if (questions.examTF != 0)
                {
                    Console.WriteLine("Enter True or False");
                    AskRandomQuestions(questions.TrueOrFalseQuestionList, questions.examTF, questions.TrueOrFalseQuestionIndex, ref score);
                }
                if (questions.examSC != 0)
                {
                    Console.WriteLine("Choose One of the following Question,Plsease enter the index of the correct choice in your answer:");
                    AskRandomQuestions(questions.chooseOneQuestionList, questions.examSC, questions.coQuestionIndex, ref score);
                }
                if (questions.examMC != 0)
                {
                    Console.WriteLine("Multiple Choice Question,Plsease enter the indices of the correct choice in your answer separated by comma:");
                    AskRandomQuestions(questions.multipleQuestionList, questions.examMC, questions.mcQuestionIndex, ref score);
                }
                if (questions.examEssay != 0)
                {
                    Console.WriteLine("Write what do you think about");
                    AskRandomQuestions(questions.eassyQuestionList, questions.examEssay, questions.eQuestionIndex, ref score);
                }
                Console.WriteLine($"\nYour Final Mark is : {score}");
            }
            else Console.WriteLine("The Exam didn't set yet.");
            Console.WriteLine("Press Enter to return to the main menu");
            Console.ReadLine();
        }
        private void AskRandomQuestions(Question[] questions, int examCount, int totalCount, ref int score)
        {
            if (examCount > totalCount)
                examCount = totalCount;//if the doctor set number of questions greater than that in the Question's Bank
            Random rnd = new Random();
            bool[] used = new bool[totalCount];

            for (int i = 0; i < examCount; i++)
            {
                int index;
                do
                {
                    index = rnd.Next(totalCount);
                } while (used[index]);
                used[index] = true;

                Question q = questions[index];
                string questionPrint=q.PrintQuestionWithoutSolution();
                Console.WriteLine(questionPrint);
                
                Console.Write(" Enter Your Answer: ");
                string? answer = Console.ReadLine();

                if (q.CheckAnswers(answer ?? ""))
                {
                    Console.WriteLine("Correct Answer");
                    score+=q.QMark;
                }
                else
                {
                    Console.WriteLine($"Wrong Answer ,: {q.GetCorrectAnswer()}");



                }
            }
        }
    }
}