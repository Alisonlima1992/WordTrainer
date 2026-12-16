using System;
using System.Collections.Generic;

namespace WordTrainer
{
    public class CNativeToForeignExercise : CExercise
    {
        public CNativeToForeignExercise(CWord word, IEnumerable<CWord> distractors, int optionsCount, Random random)
            : base(word, distractors, optionsCount, random)
        {
        }

        public override string Instruction => "Выберите слово на иностранном языке:";

        protected override string GetQuestionText(CWord word) => word.Translation;

        protected override string GetAnswerText(CWord word) => word.Foreign;
    }
}
