using System;
using System.Drawing;
using System.Windows.Forms;

public class ChildForm : Form
{
    public RichTextBox rtb;

    public ChildForm()
    {
        rtb = new RichTextBox();
        rtb.Dock = DockStyle.Fill;
        this.Controls.Add(rtb);
        this.Text = "Документ";
    }

    public void SaveFile(string path)
    {
        rtb.SaveFile(path, RichTextBoxStreamType.RichText);
    }

    public void ChangeFont(Font font)
    {
        if (rtb.SelectionFont != null)
        {
            rtb.SelectionFont = font;
        }
        else
        {
            rtb.Font = font;
        }
    }

    public void SetAlignment(HorizontalAlignment align)
    {
        if (align == HorizontalAlignment.Left)
        {
            rtb.SelectionAlignment = HorizontalAlignment.Left;
        }
        else if (align == HorizontalAlignment.Center)
        {
            rtb.SelectionAlignment = HorizontalAlignment.Center;
        }
        else if (align == HorizontalAlignment.Right)
        {
            rtb.SelectionAlignment = HorizontalAlignment.Right;
        }
        else
        {
            rtb.SelectionAlignment = HorizontalAlignment.Left;
        }
    }

    public void InsertImage(string path)
    {
        try
        {
            Image img = Image.FromFile(path);
            Clipboard.SetImage(img);
            rtb.Paste();
        }
        catch
        {
            MessageBox.Show("Помилка завантаження");
        }
    }

    public void HighlightSyntax()
    {
        int currentPos = rtb.SelectionStart;
        int currentLen = rtb.SelectionLength;

        string text = rtb.Text;
        rtb.SelectAll();
        rtb.SelectionColor = Color.Black;

        string[] words = text.Split(new char[] { ' ', '\n', '\r', '\t', '(', ')', '{', '}', '[', ']', ';', '.', ',' });
        int startPos = 0;

        foreach (string word in words)
        {
            if (word.Length > 0)
            {
                int index = rtb.Text.IndexOf(word, startPos);
                if (index != -1)
                {
                    rtb.Select(index, word.Length);

                    if (word == "public")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "private")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "class")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "void")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "int")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "string")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "if")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "else")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "new")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "using")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else if (word == "return")
                    {
                        rtb.SelectionColor = Color.Blue;
                    }
                    else
                    {
                        rtb.SelectionColor = Color.Black;
                    }

                    startPos = index + word.Length;
                }
                else
                {

                }
            }
            else
            {

            }
        }

        rtb.Select(currentPos, currentLen);
    }
}