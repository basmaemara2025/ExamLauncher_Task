using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Transactions;

namespace ExamLauncher_Task
{
    class QuestionList
    {
        public  TrueOrFalse[] TrueOrFalseQuestionList = new TrueOrFalse[10];
        public  int TrueOrFalseQuestionIndex = 0;
        public  ChooseOneQuestion[] chooseOneQuestionList = new ChooseOneQuestion[10];
        public int coQuestionIndex = 0;
        public  MultipleChoiceQuestion[] multipleQuestionList = new MultipleChoiceQuestion[10];
        public int mcQuestionIndex = 0;
        public  EassyQuestion[] eassyQuestionList = new EassyQuestion[10];
        public int eQuestionIndex = 0;
        public int numOfQ=0;
        public int examTF;
        public int examSC;
        public int examMC;
        public int examEssay;

        public void DoctorMenu()
        {
            Console.Clear();
            Console.WriteLine("1- Enter Questions\n2-Show Stored List of Questions\n3- Exam Setting ");
            int dChoice = Convert.ToInt32(Console.ReadLine());
            switch (dChoice)
            {
                case 1:
                    AddQuestions();
                   Console.WriteLine("Press Enter to return to the main menu");
                    Console.ReadLine();

                    break;
                    case 2:
                    if (TrueOrFalseQuestionIndex != 0 || coQuestionIndex != 0 || mcQuestionIndex != 0 || eQuestionIndex != 0)
                     ShowAllQuestions();
                    else
                    {
                        
                        Console.WriteLine("No Questions found in the Question's Bank,please add Questions first");
                    }

                    Console.WriteLine("Press Enter to return to the main menu");
                    Console.ReadLine();
                    break;
                    case 3://Setting Number of Exam Questions 

                    Console.WriteLine("\n=== Determine Number of Questions of every Type ===");
                    Console.Write("Number of True/False: ");
                    examTF = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Number of Single Choice Questions : ");
                    examSC = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Number of Multiple Choice: ");
                    examMC = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Number of Essay: ");
                    examEssay = Convert.ToInt32(Console.ReadLine());
                    break;
                    default:
                    Console.WriteLine("Please Enter a valid choice.");
                    break;

            }
           
            

        }
        public void AddQuestions()
        {
            do
            {
                Console.WriteLine("How many Questions you want?");
            } while (!int.TryParse(Console.ReadLine(), out numOfQ));
            int start = 1;
            do
            {
                string? qLevel;
                do
                {
                    //specify Question Level
                    Console.WriteLine("Enter the Level Of Question");
                    qLevel = Console.ReadLine();
                } while (int.TryParse(qLevel, out _));
                 
                //Specify qMark
                int qMark;

                do
                {
                    Console.WriteLine("Enter The Mark of the Question ");



                } while (!int.TryParse(Console.ReadLine(), out qMark));
                //specify Question Type
                int qType;
                do
                {
                    Console.WriteLine("Enter The Type of Question you want\n1-TrueOrFalseQuestion\n2-Choose One Question\n3-Multiple Choice Question\n4-Eassy Question");



                } while (!int.TryParse(Console.ReadLine(), out qType));

                switch (qType)
                {
                    case 1://TFQuestion
                        string? qBody;
                        string? CorrectAnswer;

                        Console.WriteLine($"Enter question number{start}");
                        qBody = Console.ReadLine();
                        Console.WriteLine("Enter the Answer :True/False");
                        QAnswer qranswer;
                        string? answer = Console.ReadLine();
                        if (answer == "True" || answer == "true" || answer == "t")
                            qranswer = QAnswer.True;
                        else qranswer = QAnswer.False;



                        TrueOrFalse trueOrFalse = new(qLevel, QType.TrueOrFalse, qBody, qMark, qranswer);
                        TrueOrFalseQuestionList[TrueOrFalseQuestionIndex] = trueOrFalse;

                        TrueOrFalseQuestionIndex++;
                        Console.WriteLine("The question saved successfully");
                        start++;
                        break;
                    case 2://COQuestion


                        Console.WriteLine($"Enter question number{start}");
                        qBody = Console.ReadLine();
                        Console.WriteLine("How many Choices");
                        int nuOfChoices = Convert.ToInt32(Console.ReadLine());
                        string?[] coanswers = new string[nuOfChoices];
                        Console.WriteLine("Enter the choices choice per line");
                        for (int i = 0; i < nuOfChoices; i++)
                        {
                            coanswers[i] = Console.ReadLine();
                        }
                        Console.WriteLine("Enter the index of the Correct Answer");
                        //QAnswer qranswer;
                        CorrectAnswer = Console.ReadLine();
                        ChooseOneQuestion chooseOneQuestion = new ChooseOneQuestion(qLevel, QType.ChooseOne, qBody, qMark, coanswers, CorrectAnswer);
                        chooseOneQuestionList[coQuestionIndex] = chooseOneQuestion;

                        coQuestionIndex++;
                        Console.WriteLine("The question saved successfully");
                        start++;
                        break;
                    case 3://Multiple Choice Question

                        Console.WriteLine($"Enter question number{start}");
                        qBody = Console.ReadLine();
                        Console.WriteLine("How many Choices");
                        nuOfChoices = Convert.ToInt32(Console.ReadLine());

                        int fCAnswer, sCAnswer = 0;
                        string?[] cmanswers = new string[nuOfChoices];
                        Console.WriteLine("Enter the choices choice per line ");
                        for (int i = 0; i < nuOfChoices; i++)
                        {
                            cmanswers[i] = Console.ReadLine();
                        }
                        Console.WriteLine("Enter the index of the first Correct Answer");
                        fCAnswer = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter the index of the second Correct Answer");
                        sCAnswer = Convert.ToInt32(Console.ReadLine());
                        MultipleChoiceQuestion multipleChoiceQuestion = new MultipleChoiceQuestion(qLevel, QType.ChooseMultiple, qBody, qMark, cmanswers, fCAnswer, sCAnswer);
                        multipleQuestionList[mcQuestionIndex] = multipleChoiceQuestion;

                        mcQuestionIndex++;
                        Console.WriteLine("The question saved successfully");
                        start++;
                        break;
                    case 4:

                        Console.WriteLine($"Enter question number {start}");
                        qBody = Console.ReadLine();

                        Console.WriteLine("Enter the Correct Answer");
                        //QAnswer qranswer;
                        CorrectAnswer = Console.ReadLine();
                        EassyQuestion eassyQuestion = new EassyQuestion(qLevel, QType.EsseyQuestion, qBody, qMark, CorrectAnswer);
                        eassyQuestionList[eQuestionIndex] = eassyQuestion;
                        eQuestionIndex++;
                        Console.WriteLine("The question saved successfully");
                        start++;
                        break;

                    default:
                        Console.WriteLine("Please Choose a correct Question Type");

                        break;
                }
            } while (start <= numOfQ);
        }
       
        public void  PrintQuestions(Question[] questions, int count, string typeName)
        {
            
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\n--{typeName}--");
                Console.WriteLine($"QLevel: {questions[i].QLevel}, Question Mark : {questions[i].QMark}");

               
                Console.WriteLine($"{ questions[i].QBody}  {questions[i].GetCorrectAnswer()}");
            }
        }
        public  void ShowAllQuestions()
        {
            int total = TrueOrFalseQuestionIndex + coQuestionIndex + mcQuestionIndex + eQuestionIndex;
            Console.WriteLine($"\n========= {total} Stored Questions : ========= ");
            PrintQuestions(TrueOrFalseQuestionList, TrueOrFalseQuestionIndex, "True/False");
            PrintQuestions(chooseOneQuestionList, coQuestionIndex, "Choose one Of the Following");
            PrintQuestions(multipleQuestionList, mcQuestionIndex, "Multiple Choice Question");
            PrintQuestions(eassyQuestionList, eQuestionIndex, "Eassey Question");




        }


    }
}
