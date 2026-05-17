using System;
using System.Linq;

namespace TSVFile
{
    public class WordItem
    {
        public string Word { get; set; } = string.Empty;
        public string Phonogram { get; set; } = string.Empty;
        public string SoundPath { get; set; } = string.Empty;
        public string Explain { get; set; } = string.Empty;

        public WordItem(string line)
        {
            string[] fields = line.Split('\t');

            if (fields.Length >= 3)
            {
                Word = fields[0];
                Phonogram = fields[1];
                SoundPath = fields[2];
                Explain = string.Join(Environment.NewLine, fields.Skip(3));
            }
        }

        public override string ToString()
        {
            return Word;
        }
    }
}
