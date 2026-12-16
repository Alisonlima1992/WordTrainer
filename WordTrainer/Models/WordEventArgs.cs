using System;

namespace WordTrainer
{
    public class WordEventArgs : EventArgs
    {
        public CWord Word { get; }

        public WordEventArgs(CWord word)
        {
            Word = word;
        }
    }
}
