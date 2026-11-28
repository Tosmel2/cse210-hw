using System;
using System.Text;

public class Word
{
    private string _text;
    private bool _isHidden;

    public Word(string text)
    {
        _text = text;
        _isHidden = false;
    }

    public void Hide()
    {
        _isHidden = true;
    }

    public void Show()
    {
        _isHidden = false;
    }

    public bool IsHidden()
    {
        return _isHidden;
    }

    public string GetDisplayText()
    {
        if (!_isHidden)
        {
            return _text;
        }

        StringBuilder hiddenBuilder = new StringBuilder(_text.Length);
        foreach (char c in _text)
        {
            if (char.IsLetter(c))
            {
                hiddenBuilder.Append('_');
            }
            else
            {
                hiddenBuilder.Append(c);
            }
        }

        return hiddenBuilder.ToString();
    }
}