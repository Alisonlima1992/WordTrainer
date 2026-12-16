using System;
using System.Collections.Generic;

namespace WordTrainer
{
    public class CForeignToNativeExercise : CExercise
    {
        public CForeignToNativeExercise(CWord word, IEnumerable<CWord> distractors, int optionsCount, Random random)
            : base(word, distractors, optionsCount, random)
        {
        }

        public override string Instruction => "Выберите правильный перевод:";

        protected override string GetQuestionText(CWord word) => word.Foreign;

        protected override string GetAnswerText(CWord word) => word.Translation;
    }
}
