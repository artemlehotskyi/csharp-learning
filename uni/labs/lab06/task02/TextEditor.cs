class TextEditor
{
    private Stack<string> undoStack = new Stack<string>();
    private Stack<string> redoStack = new Stack<string>();

    public string Text
    {
        get { return string.Concat(undoStack.Reverse()); }
    }

    public void Type(string text)
    {
        undoStack.Push(text);
        redoStack.Clear();
    }

    public bool Undo()
    {
        if (undoStack.Count == 0)
        {
            return false;
        }

        redoStack.Push(undoStack.Pop());
        return true;
    }

    public bool Redo()
    {
        if (redoStack.Count == 0)
        {
            return false;
        }

        undoStack.Push(redoStack.Pop());
        return true;
    }
}
