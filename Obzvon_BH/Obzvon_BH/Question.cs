using System;

namespace Obzvon_BH
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public int Category { get; set; } // 1: фиксированные, 2: группа из 15, 3: случайные из 80
        public string[] Variants { get; set; } // Для вопросов категории 2 (3 варианта)

        public Question(int id, string text, int category, string[] variants = null)
        {
            Id = id;
            Text = text;
            Category = category;
            Variants = variants;
        }
    }
}