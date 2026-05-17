using System.Collections.ObjectModel;

namespace TSVFile
{
    public class WordCollection : Collection<WordItem>
    {
        public void LoadFromStringArray(string[] lines)
        {
            Clear();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                WordItem item = new WordItem(line);
                if (!string.IsNullOrWhiteSpace(item.Word))
                {
                    Add(item);
                }
            }
        }
    }
}
