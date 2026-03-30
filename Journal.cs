using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace полки
{
    internal class Journal<T> where T : IJournalEntry
    {
        private List<T> entries = new List<T>();

        public void Add(T entry)
        {
            entries.Add(entry);
        }
        public IEnumerable<T> GetAll()
        {
            return entries.AsReadOnly();
        }

        public void SaveToFile(string filePath)
        {
            var lines = entries.Select(x => x.ToLogLine()).ToList();
            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath)) return;

            try
            {
                var lines = File.ReadAllLines(filePath, Encoding.UTF8);
                foreach (var line in lines)
                {
                    if (string.IsNullOrEmpty(line)) continue;

                    if (typeof(T) == typeof(PlacedEvent))
                    {
                        Add((T)(object)PlacedEvent.FromLogLine(line));
                    }
                    else if (typeof(T) == typeof(TakenEvent))
                    {
                        Add((T)(object)TakenEvent.FromLogLine(line));
                    }
                    else if (typeof(T) == typeof(MovedEvent))
                    {
                        Add((T)(object)MovedEvent.FromLogLine(line));
                    }
                    else if (typeof(T) == typeof(FailedAttemptEvent))
                    {
                        Add((T)(object)FailedAttemptEvent.FromLogLine(line));
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки файла {filePath}: {ex.Message}");
            }
        }
    }
}
