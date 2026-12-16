using System;
using System.Text.Json.Serialization;

namespace WordTrainer
{
    public class CWord
    {
        public string Foreign { get; }
        public string Translation { get; }
        public string Category { get; }

        [JsonConstructor]
        public CWord(string foreign, string translation, string category)
        {
            if (string.IsNullOrWhiteSpace(foreign))
                throw new ArgumentException("Введите слово на иностранном языке.");
            if (string.IsNullOrWhiteSpace(translation))
                throw new ArgumentException("Введите перевод слова.");
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Укажите категорию.");

            Foreign = foreign.Trim();
            Translation = translation.Trim();
            Category = category.Trim();
        }

        public bool IsSameWord(CWord other)
        {
            return string.Equals(Foreign, other.Foreign, StringComparison.OrdinalIgnoreCase)
                && string.Equals(Category, other.Category, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString() => $"{Foreign} - {Translation}";
    }
}
