using System;

namespace WordTrainer
{
    public class ExerciseEventArgs : EventArgs
    {
        public CExercise Exercise { get; }

        public ExerciseEventArgs(CExercise exercise)
        {
            Exercise = exercise;
        }
    }

    public class AnswerEventArgs : EventArgs
    {
        public CExercise Exercise { get; }
        public string SelectedAnswer { get; }
        public bool IsCorrect { get; }

        public AnswerEventArgs(CExercise exercise, string selectedAnswer, bool isCorrect)
        {
            Exercise = exercise;
            SelectedAnswer = selectedAnswer;
            IsCorrect = isCorrect;
        }
    }
}
