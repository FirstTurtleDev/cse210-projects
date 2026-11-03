using System;
using System.Collections.Generic;
using System.IO;

class Journal
{
    public List<Entry> entries = new List<Entry>();

    public void AddEntry(Entry entry)
    {
        entries.Add(entry);
    }

    public void DisplayAll()
    {
        if (entries.Count == 0)
        {
            Console.WriteLine("Your journal is empty.");
        }

        foreach (Entry entry in entries)
        {
            Console.WriteLine(entry.Info());
            Console.WriteLine();
        }
    }

    public void SaveToFile(string filename)
    {
        List<string> lines = new List<string>();

        foreach (Entry entry in entries)
        {
            lines.Add(entry.date);
            lines.Add(entry.promptText);
            lines.Add(entry.entryText);
        }

        File.WriteAllLines(filename, lines);
        Console.WriteLine("Journal saved.");
    }

    public void LoadFromFile(string filename)
    {
        if (File.Exists(filename))
        {
            string[] lines = File.ReadAllLines(filename);

            // Every entry has three lines: date, prompt, and response.
            if (lines.Length % 3 == 0)
            {
                entries.Clear();

                for (int i = 0; i < lines.Length; i += 3)
                {
                    Entry entry = new Entry();
                    entry.date = lines[i];
                    entry.promptText = lines[i + 1];
                    entry.entryText = lines[i + 2];
                    AddEntry(entry);
                }

                Console.WriteLine("Journal loaded.");
            }
            else
            {
                Console.WriteLine("This file does not have three lines per entry.");
            }
        }
        else
        {
            Console.WriteLine("File not found.");
        }
    }
}
