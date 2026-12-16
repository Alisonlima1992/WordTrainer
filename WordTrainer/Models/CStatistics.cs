using System;

namespace WordTrainer
{
    public class CStatisticsData
    {
        public int Correct { get; set; }
        public int Wrong { get; set; }
    }

    public class CStatistics
    {
        public int Correct { get; private set; }
        public int Wrong { get; private set; }

        public int Total => Correct + Wrong;

        public double Accuracy => Total == 0 ? 0 : 100.0 * Correct / Total;

        public event EventHandler? Changed;

        public void RegisterAnswer(bool isCorrect)
        {
            if (isCorrect)
                Correct++;
            else
                Wrong++;
            Changed?.Invoke(this, EventArgs.Empty);
        }

        public void Reset()
        {
            Correct = 0;
            Wrong = 0;
            Changed?.Invoke(this, EventArgs.Empty);
        }

        public CStatisticsData ToData() => new CStatisticsData { Correct = Correct, Wrong = Wrong };

        public void Restore(CStatisticsData data)
        {
            Correct = Math.Max(0, data.Correct);
            Wrong = Math.Max(0, data.Wrong);
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
