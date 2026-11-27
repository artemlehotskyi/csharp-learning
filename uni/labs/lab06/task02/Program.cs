TextEditor editor = new TextEditor();

int n = int.Parse(Console.ReadLine()!);

for (int i = 0; i < n; i++)
{
    editor.Type(Console.ReadLine()!);
}
PrintText(editor);

int k = int.Parse(Console.ReadLine()!);

for (int i = 0; i < k; i++)
{
    editor.Undo();
}
PrintText(editor);

int r = int.Parse(Console.ReadLine()!);

for (int i = 0; i < r; i++)
{
    editor.Redo();
}
PrintText(editor);

editor.Type(Console.ReadLine()!);

if (editor.Redo())
{
    Console.WriteLine("OK");
}
else
{
    Console.WriteLine("FAIL");
}
PrintText(editor);


static void PrintText(TextEditor editor)
{
    if (editor.Text == "")
    {
        Console.WriteLine("EMPTY");
    }
    else
    {
        Console.WriteLine(editor.Text);
    }
}
