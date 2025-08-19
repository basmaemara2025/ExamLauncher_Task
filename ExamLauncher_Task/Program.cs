namespace ExamLauncher_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            QuestionList questionList = new QuestionList();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Please Choose your Mood!");
                Console.WriteLine("1-Doctor Mode\n2-Student Mode (Take Exam)\n3-Exit");
                string choice = Console.ReadLine();
                if (choice == "1")
                {

                    questionList.DoctorMenu();
                }
                else if (choice == "2")
                {

                    if (questionList.multipleQuestionList.Any(q => q != null) || questionList.TrueOrFalseQuestionList.Any(q => q != null) || questionList.chooseOneQuestionList.Any(q => q != null) || questionList.eassyQuestionList.Any(q => q != null))
                    {
                        Exam exam = new Exam();
                        exam.ShowExam(questionList);
                        
                    }
                    else { Console.WriteLine("Exam still Un ready");
                        Console.WriteLine("Press Enter to return to the main menu");
                        Console.ReadLine();
                    }
                }
                else if (choice == "3") { Console.WriteLine("Exitting the Application"); return; }
                else { Console.WriteLine("Invalid choice");
                    Console.WriteLine("Press Enter to return to the main menu");
                    Console.ReadLine();

                }
            }
        }
    }
}
