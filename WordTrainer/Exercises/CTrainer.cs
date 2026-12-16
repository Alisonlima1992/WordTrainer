using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer
{
    public class CTrainer
    {
        public const int OptionsCount = 4;
        public const int MinWordsForExercise = 2;

        private readonly CWordDictionary dictionary;
        private readonly Random random = new Random();

        public CStatistics Statistics { get; }
        public CExercise? CurrentExercise { get; private set; }
        public bool IsAnswered { get; private set; }
        public TrainingDirection Direction { get; set; } = TrainingDirection.ForeignToNative;

        public event EventHandler<ExerciseEventArgs>? ExerciseStarted;

        public event EventHandler<AnswerEventArgs>? AnswerChecked;

        public CTrainer(CWordDictionary dictionary, CStatistics statistics)
        {
            this.dictionary = dictionary;
            Statistics = statistics;
        }

        public bool CanTrain => dictionary.Count >= MinWordsForExercise;

        public void StartExercise(CWord word)
        {
            if (!CanTrain)
                throw new InvalidOperationException($"Для тренировки нужно хотя бы {MinWordsForExercise} слова в словаре.");

            List<CWord> sameCategory = dictionary.GetWords(word.Category).Where(w => w != word).ToList();
            List<CWord> others = dictionary.AllWords.Where(w => w.Category != word.Category).ToList();
            IEnumerable<CWord> distractors = sameCategory.Count >= OptionsCount - 1
                ? sameCategory
                : sameCategory.Concat(others.OrderBy(_ => random.Next()));

            CurrentExercise = Direction == TrainingDirection.ForeignToNative
                ? new CForeignToNativeExercise(word, distractors, OptionsCount, random)
                : new CNativeToForeignExercise(word, distractors, OptionsCount, random);

            IsAnswered = false;
            ExerciseStarted?.Invoke(this, new ExerciseEventArgs(CurrentExercise));
        }

        public void StartRandomExercise(string category)
        {
            List<CWord> words = dictionary.GetWords(category);
            if (words.Count == 0)
                throw new InvalidOperationException($"В категории \"{category}\" нет слов.");

            if (words.Count > 1 && CurrentExercise != null)
                words.Remove(CurrentExercise.Word);

            StartExercise(words[random.Next(words.Count)]);
        }

        public void Answer(string selected)
        {
            if (CurrentExercise == null || IsAnswered)
                return;

            IsAnswered = true;
            bool isCorrect = CurrentExercise.IsCorrect(selected);
            Statistics.RegisterAnswer(isCorrect);
            AnswerChecked?.Invoke(this, new AnswerEventArgs(CurrentExercise, selected, isCorrect));
        }
    }
}
