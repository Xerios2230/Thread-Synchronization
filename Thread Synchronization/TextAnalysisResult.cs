using System.Threading;

namespace Thread_Synchronization;

public class TextAnalysisResult
{
    private readonly object _syncRoot = new();
    private int _words;
    private int _lines;
    private int _punctuation;

    public int Words
    {
        get
        {
            Monitor.Enter(_syncRoot);
            try
            {
                return _words;
            }
            finally
            {
                Monitor.Exit(_syncRoot);
            }
        }
    }

    public int Lines
    {
        get
        {
            Monitor.Enter(_syncRoot);
            try
            {
                return _lines;
            }
            finally
            {
                Monitor.Exit(_syncRoot);
            }
        }
    }

    public int Punctuation
    {
        get
        {
            Monitor.Enter(_syncRoot);
            try
            {
                return _punctuation;
            }
            finally
            {
                Monitor.Exit(_syncRoot);
            }
        }
    }

    public void Add(int words, int lines, int punctuation)
    {
        Monitor.Enter(_syncRoot);
        try
        {
            Interlocked.Add(ref _words, words);
            Interlocked.Add(ref _lines, lines);
            Interlocked.Add(ref _punctuation, punctuation);
        }
        finally
        {
            Monitor.Exit(_syncRoot);
        }
    }
}
