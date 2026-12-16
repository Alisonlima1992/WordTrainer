using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer
{
    public abstract class CExercise
    {
        private readonly List<string> options;

        public CWord Word { get; }

        public string Question => GetQuestionText(Word);

        public string CorrectAnswer => GetAnswerText(Word);

        public IReadOnlyList<string> Options => options.AsReadOnly();

        public abstract string Instruction { get; }

        protected CExercise(CWord word, IEnumerable<CWord> distractors, int optionsCount, Random random)
        {
            Word = word;

            List<string> wrong = distractors
                .Select(GetAnswerText)
                .Where(a => !string.Equals(a, CorrectAnswer, StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(_ => random.Next())
                .Take(optionsCount - 1)
                .ToList();

            wrong.Add(CorrectAnswer);
            options = wrong.OrderBy(_ => random.Next()).ToList();
        }

        public bool IsCorrect(string answer)
        {
            return string.Equals(answer, CorrectAnswer, StringComparison.OrdinalIgnoreCase);
        }

        protected abstract string GetQuestionText(CWord word);
        protected abstract string GetAnswerText(CWord word);
    }
}
