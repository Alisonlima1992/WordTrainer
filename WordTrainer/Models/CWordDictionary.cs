using System;
using System.Collections.Generic;
using System.Linq;

namespace WordTrainer
{
    public class CWordDictionary
    {
        private readonly List<CWord> words = new List<CWord>();

        public event EventHandler<WordEventArgs>? WordAdded;

        public event EventHandler? DictionaryLoaded;

        public int Count => words.Count;

        public IReadOnlyList<CWord> AllWords => words.AsReadOnly();

        public List<string> GetCategories()
        {
            return words.Select(w => w.Category)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(c => c)
                        .ToList();
        }

        public List<CWord> GetWords(string category)
        {
            return words.Where(w => string.Equals(w.Category, category, StringComparison.OrdinalIgnoreCase))
                        .OrderBy(w => w.Foreign)
                        .ToList();
        }

        public bool Contains(CWord word) => words.Any(w => w.IsSameWord(word));

        public void AddWord(CWord word)
        {
            if (Contains(word))
                throw new ArgumentException($"Слово \"{word.Foreign}\" уже есть в категории \"{word.Category}\".");

            words.Add(word);
            WordAdded?.Invoke(this, new WordEventArgs(word));
        }

        public void Load(IDataStorage<List<CWord>> storage)
        {
            List<CWord> loaded = storage.Load();

            words.Clear();
            foreach (CWord word in loaded)
            {
                if (!Contains(word))
                    words.Add(word);
            }
            DictionaryLoaded?.Invoke(this, EventArgs.Empty);
        }

        public void Save(IDataStorage<List<CWord>> storage)
        {
            storage.Save(new List<CWord>(words));
        }
    }
}
