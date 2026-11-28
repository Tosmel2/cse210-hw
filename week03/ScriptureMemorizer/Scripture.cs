using System;
using System.Collections.Generic;
using System.Text;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;
    private Random _random;

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = new List<Word>();
        _random = new Random();

        string[] tokens = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (string token in tokens)
        {
            _words.Add(new Word(token));
        }
    }

    public void HideRandomWords(int numberToHide)
    {
        List<int> availableIndices = new List<int>();
        for (int i = 0; i < _words.Count; i++)
        {
            if (!_words[i].IsHidden())
            {
                availableIndices.Add(i);
            }
        }

        int wordsToHideCount = Math.Min(numberToHide, availableIndices.Count);
        for (int i = 0; i < wordsToHideCount; i++)
        {
            int randomListIndex = _random.Next(availableIndices.Count);
            int wordIndex = availableIndices[randomListIndex];
            _words[wordIndex].Hide();
            availableIndices.RemoveAt(randomListIndex);
        }
    }

    public string GetDisplayText()
    {
        StringBuilder builder = new StringBuilder();
        builder.AppendLine(_reference.GetDisplayText());
        builder.AppendLine();

        for (int i = 0; i < _words.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(' ');
            }
            builder.Append(_words[i].GetDisplayText());
        }

        return builder.ToString();
    }

    public bool IsCompletelyHidden()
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