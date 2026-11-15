using System;
using System.Collections.Generic;
using System.Linq;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;

    public Scripture(string book, int chapter, int verse, string text)
    {
        _reference = new Reference(book, chapter, verse);
        _words = SplitTextIntoWords(text);
    }

    public Scripture(string book, int chapter, int startVerse, int endVerse, string text)
    {
        _reference = new Reference(book, chapter, startVerse, endVerse);
        _words = SplitTextIntoWords(text);
    }

    private List<Word> SplitTextIntoWords(string text)
    {
        string[] parts = text.Split(' ');
        List<Word> words = new List<Word>();

        foreach (string part in parts)
        {
            if (!string.IsNullOrWhiteSpace(part))
            {
                words.Add(new Word(part));
            }
        }

        return words;
    }

    public string GetReferenceText()
    {
        return _reference.GetDisplayText();
    }

    public string GetDisplayText()
    {
        string displayText = "";

        foreach (Word word in _words)
        {
            displayText += word.GetDisplayText() + " ";
        }

        return displayText.Trim();
    }

    public void HideRandomWords()
    {
        Random random = new Random();
        List<int> availableIndexes = new List<int>();

        for (int i = 0; i < _words.Count; i++)
        {
            if (!_words[i].IsHidden())
            {
                availableIndexes.Add(i);
            }
        }

        if (availableIndexes.Count == 0)
        {
            return;
        }

        int numberToHide = Math.Min(3, availableIndexes.Count);
        List<int> chosenIndexes = new List<int>();

        while (chosenIndexes.Count < numberToHide)
        {
            int randomIndex = random.Next(availableIndexes.Count);
            int selectedIndex = availableIndexes[randomIndex];

            if (!chosenIndexes.Contains(selectedIndex))
            {
                chosenIndexes.Add(selectedIndex);
            }
        }

        foreach (int index in chosenIndexes)
        {
            _words[index].Hide();
        }
    }

    public bool AllWordsHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }

        return true;
    }
}
