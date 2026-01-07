using System;
using System.Collections.Generic;
using System.Linq;

namespace Obzvon_BH
{
    public class QuizSession
    {
        private Random random = new Random();
        private List<Question> allQuestions;
        private List<Question> selectedQuestions = new List<Question>();
        private int currentQuestionIndex = 0;
        private double totalScore = 0;
        private List<int> badAnswerQuestionNumbers = new List<int>();

        public int TotalQuestions => 25;
        public int CurrentQuestionNumber => currentQuestionIndex + 1;
        public Question CurrentQuestion => currentQuestionIndex < selectedQuestions.Count ? selectedQuestions[currentQuestionIndex] : null;
        public double Score => totalScore;
        public bool IsCompleted => currentQuestionIndex >= TotalQuestions;
        public List<int> BadAnswerQuestionNumbers => badAnswerQuestionNumbers;

        public void Initialize(List<Question> questions)
        {
            allQuestions = questions;
            selectedQuestions.Clear();
            currentQuestionIndex = 0;
            totalScore = 0;
            badAnswerQuestionNumbers.Clear();

            // 1-10: Фиксированные вопросы
            selectedQuestions.AddRange(allQuestions.Where(q => q.Category == 1).Take(10));

            // 11-21: Случайные вопросы категории 2
            var category2Questions = allQuestions.Where(q => q.Category == 2).ToList();
            Shuffle(category2Questions);

            // Проверяем, что есть достаточно вопросов
            if (category2Questions.Count < 11)
            {
                throw new Exception($"Недостаточно вопросов категории 2. Нужно 11, есть {category2Questions.Count}");
            }

            for (int i = 0; i < 11; i++)
            {
                var questionTemplate = category2Questions[i];

                // Проверяем, есть ли варианты
                if (questionTemplate.Variants != null && questionTemplate.Variants.Length > 0)
                {
                    var variantIndex = random.Next(0, questionTemplate.Variants.Length);
                    var variantQuestion = new Question(
                        questionTemplate.Id * 100 + variantIndex,
                        questionTemplate.Variants[variantIndex],
                        2
                    );
                    selectedQuestions.Add(variantQuestion);
                }
                else
                {
                    selectedQuestions.Add(questionTemplate);
                }
            }

            // 22-25: Фиксированные вопросы в конце
            var category3Questions = allQuestions.Where(q => q.Category == 3).ToList();

            if (category3Questions.Count < 4)
            {
                throw new Exception($"Недостаточно вопросов категории 3. Нужно 4, есть {category3Questions.Count}");
            }

            selectedQuestions.AddRange(category3Questions.Take(4));
        }

        public void SubmitAnswer(double points)
        {
            totalScore += points;
            if (points == 0 && (CurrentQuestionNumber == 24 || CurrentQuestionNumber == 25))
            {
                badAnswerQuestionNumbers.Add(CurrentQuestionNumber);
            }
            currentQuestionIndex++;
        }

        private void Shuffle<T>(List<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}