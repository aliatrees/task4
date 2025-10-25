namespace task4
{
    class Question
    {
        public string Text { get; set; }
        public string Type { get; set; }
        public string Level { get; set; }
        public double Grade { get; set; }
        public List<string> CorrectAnswers { get; set; } 
        public List<string> Options { get; set; }

        public Question(string text, string type, string level, double grade, List<string> correctAnswers, List<string> options = null)
        {
            Text = text;
            Type = type;
            Level = level;
            Grade = grade;
            CorrectAnswers = correctAnswers;
            Options = options;
        }

        public void Display()
        {
           
            Console.WriteLine($"Question: {Text}");
            Console.WriteLine($"Type: {Type}");
            Console.WriteLine($"Level: {Level}");
            Console.WriteLine($"Grade: {Grade}");

        
            if ((Type == "Choose One" || Type == "Multiple Choices") && Options != null && Options.Count > 0)
            {

                Console.WriteLine("Options:");

                for (int i = 0; i < Options.Count; i++)

                {
                    Console.WriteLine($"{i + 1}) {Options[i]}");
                }
            }

          
            if (Type == "True/False")
            {
                Console.WriteLine("1) True");

                Console.WriteLine("2) False");
            }
        }
    }

    class ExaminationSystem
    {
        private List<Question> questions = new List<Question>();

        public void Start()
        {
            Console.WriteLine("Select Mode: (1) Doctor  (2) Student");

            int mode = Convert.ToInt32(Console.ReadLine());

            if (mode == 1)

            {

                DoctorMode();

                StudentMode();
            }

            else if (mode == 2)
            
            {
                StudentMode();
            }
            
            else
            
            {
                Console.WriteLine("Invalid Choice!");
            }
        }

        private void DoctorMode()
        {
            Console.Write("Enter number of questions: ");

            int numQuestions = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < numQuestions; i++)

            {
                Console.WriteLine($"\n--- Question ---");

                Console.WriteLine("Select question type:");
                Console.WriteLine("1) True/False");
                Console.WriteLine("2) Choose One");
                Console.WriteLine("3) Multiple Choices");

                int typeChoice = Convert.ToInt32(Console.ReadLine());

                string type = "";
                if (typeChoice == 1)
                    type = "True/False";

                else if (typeChoice == 2)
                    type = "Choose One";
                
                else if (typeChoice == 3)
                    type = "Multiple Choices";
                
                else
                {
                    Console.WriteLine("Invalid choice & Default will be Choose One.");
                    type = "Choose One";
                }

                
                Console.WriteLine("Select difficulty level:");

                Console.WriteLine("1) Easy");
                Console.WriteLine("2) Medium");
                Console.WriteLine("3) Hard");

                int levelChoice = Convert.ToInt32(Console.ReadLine());

                string level = "";

                if (levelChoice == 1)
                    level = "Easy";

                else if (levelChoice == 2)
                    level = "Medium";

                else if (levelChoice == 3)
                    level = "Hard";

                else
                {
                    Console.WriteLine("Invalid choice & Defaulting to Medium.");
                    level = "Medium";
                }

                
                Console.Write("Enter question text: ");
                string text = Console.ReadLine();

               
                Console.Write("Enter question grade: ");
                double grade = Convert.ToDouble(Console.ReadLine());

                List<string> options = null;

                List<string> correctAnswers = new List<string>();

               
                if (type == "Choose One" || type == "Multiple Choices")
                {

                    Console.Write("Enter number of options: ");
                    
                    int optionCount = Convert.ToInt32(Console.ReadLine());
                    
                    options = new List<string>();

                    for (int j = 0; j < optionCount; j++)
                    
                    {
                    
                        Console.Write($"Enter option {j + 1}: ");

                        string option = Console.ReadLine();
                        
                        options.Add(option);
                    }

                    if (type == "Choose One")
                    {
                        Console.Write("Enter correct answer number (Example:-   2  ): ");
                        
                        int correctNum = Convert.ToInt32(Console.ReadLine());
                        
                        if (correctNum > 0 && correctNum <= options.Count)

                            correctAnswers.Add(options[correctNum - 1]);
                        
                        else
                        
                            Console.WriteLine("Invalid choice & No correct answer added.");
                    }

                    else if (type == "Multiple Choices")
                    
                    {
                        Console.WriteLine("Enter correct answer numbers separated by commas (EXAMPLE:-   1,3  ): ");
                        
                        string correctInput = Console.ReadLine();
                    
                        string[] parts = correctInput.Split(',');

                        for (int k = 0; k < parts.Length; k++)
                        {
                            string part = parts[k].Trim();
                            int num = 0;

                            int.TryParse(part, out num);
                            
                            if (num > 0 && num <= options.Count)
                            {
                            
                                correctAnswers.Add(options[num - 1]);
                            }

                        }
                    }
                }

                else if (type == "True/False")
                {
                    Console.WriteLine("Select correct answer: (1) True  (2) False");

                    int tfAnswer = Convert.ToInt32(Console.ReadLine());

                    if (tfAnswer == 1)
                        correctAnswers.Add("True");

                    else if (tfAnswer == 2)
                        correctAnswers.Add("False");
                    
                    else
                    {
                        Console.WriteLine("Invalid choice & Defaulting to True");
                        correctAnswers.Add("True");
                    }
                }

               
                Question q = new Question(text, type, level, grade, correctAnswers, options);
                questions.Add(q);
            }

            Console.WriteLine("\n All questions added successfully \n");
        }

        private void StudentMode()
        {
            if (questions.Count == 0)
            {
                Console.WriteLine("No questions available & the doctor must add questions first");
                return;
            }

            Console.WriteLine("\n Student Mode ");

            for (int i = 0; i < questions.Count; i++)
            {
                questions[i].Display();
            }

            Console.WriteLine("\n the end of Exam Good luck");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ExaminationSystem system = new ExaminationSystem();
            system.Start();

            Console.WriteLine("\nPress Enter to exit");
            
        }
    }
}