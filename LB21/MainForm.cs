using System;
using System.Drawing;
using System.Windows.Forms;

public class MainForm : Form
{
    private MenuStrip menuStrip;
    private ToolStripMenuItem fileMenu;
    private ToolStripMenuItem newMenuItem;
    private ToolStripMenuItem saveMenuItem;
    private ToolStripMenuItem formatMenu;
    private ToolStripMenuItem fontMenuItem;
    private ToolStripMenuItem alignLeftItem;
    private ToolStripMenuItem alignCenterItem;
    private ToolStripMenuItem alignRightItem;
    private ToolStripMenuItem langMenu;
    private ToolStripMenuItem langUaItem;
    private ToolStripMenuItem langEnItem;
    private ToolStripMenuItem insertImageItem;
    private ToolStripMenuItem syntaxHighlightItem;

    public MainForm()
    {
        this.IsMdiContainer = true;
        this.Text = "MDI Редактор";
        this.Size = new Size(800, 600);

        menuStrip = new MenuStrip();
        fileMenu = new ToolStripMenuItem("Файл");
        newMenuItem = new ToolStripMenuItem("Новий");
        saveMenuItem = new ToolStripMenuItem("Зберегти");

        formatMenu = new ToolStripMenuItem("Формат");
        fontMenuItem = new ToolStripMenuItem("Шрифт");
        alignLeftItem = new ToolStripMenuItem("Вліво");
        alignCenterItem = new ToolStripMenuItem("По центру");
        alignRightItem = new ToolStripMenuItem("Вправо");

        langMenu = new ToolStripMenuItem("Мова");
        langUaItem = new ToolStripMenuItem("Українська");
        langEnItem = new ToolStripMenuItem("English");

        insertImageItem = new ToolStripMenuItem("Зображення");
        syntaxHighlightItem = new ToolStripMenuItem("Підсвітка С#");

        fileMenu.DropDownItems.Add(newMenuItem);
        fileMenu.DropDownItems.Add(saveMenuItem);

        formatMenu.DropDownItems.Add(fontMenuItem);
        formatMenu.DropDownItems.Add(alignLeftItem);
        formatMenu.DropDownItems.Add(alignCenterItem);
        formatMenu.DropDownItems.Add(alignRightItem);

        langMenu.DropDownItems.Add(langUaItem);
        langMenu.DropDownItems.Add(langEnItem);

        menuStrip.Items.Add(fileMenu);
        menuStrip.Items.Add(formatMenu);
        menuStrip.Items.Add(langMenu);
        menuStrip.Items.Add(insertImageItem);
        menuStrip.Items.Add(syntaxHighlightItem);

        this.MainMenuStrip = menuStrip;
        this.Controls.Add(menuStrip);

        newMenuItem.Click += NewMenuItem_Click;
        saveMenuItem.Click += SaveMenuItem_Click;
        fontMenuItem.Click += FontMenuItem_Click;
        alignLeftItem.Click += AlignLeftItem_Click;
        alignCenterItem.Click += AlignCenterItem_Click;
        alignRightItem.Click += AlignRightItem_Click;
        langUaItem.Click += LangUaItem_Click;
        langEnItem.Click += LangEnItem_Click;
        insertImageItem.Click += InsertImageItem_Click;
        syntaxHighlightItem.Click += SyntaxHighlightItem_Click;
    }

    private void NewMenuItem_Click(object sender, EventArgs e)
    {
        ChildForm child = new ChildForm();
        child.MdiParent = this;
        child.Show();
    }

    private void SaveMenuItem_Click(object sender, EventArgs e)
    {
        if (this.ActiveMdiChild != null)
        {
            if (this.ActiveMdiChild is ChildForm)
            {
                ChildForm activeChild = (ChildForm)this.ActiveMdiChild;
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "RTF Files|*.rtf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    activeChild.SaveFile(sfd.FileName);
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("Помилка вікна");
            }
        }
        else
        {
            MessageBox.Show("Немає відкритого документа");
        }
    }

    private void FontMenuItem_Click(object sender, EventArgs e)
    {
        if (this.ActiveMdiChild != null)
        {
            if (this.ActiveMdiChild is ChildForm)
            {
                FontDialog fd = new FontDialog();
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    ((ChildForm)this.ActiveMdiChild).ChangeFont(fd.Font);
                }
                else
                {

                }
            }
            else
            {

            }
        }
        else
        {

        }
    }

    private void AlignLeftItem_Click(object sender, EventArgs e)
    {
        if (this.ActiveMdiChild != null)
        {
            if (this.ActiveMdiChild is ChildForm)
            {
                ((ChildForm)this.ActiveMdiChild).SetAlignment(HorizontalAlignment.Left);
            }
            else
            {

            }
        }
        else
        {

        }
    }

    private void AlignCenterItem_Click(object sender, EventArgs e)
    {
        if (this.ActiveMdiChild != null)
        {
            if (this.ActiveMdiChild is ChildForm)
            {
                ((ChildForm)this.ActiveMdiChild).SetAlignment(HorizontalAlignment.Center);
            }
            else
            {

            }
        }
        else
        {

        }
    }

    private void AlignRightItem_Click(object sender, EventArgs e)
    {
        if (this.ActiveMdiChild != null)
        {
            if (this.ActiveMdiChild is ChildForm)
            {
                ((ChildForm)this.ActiveMdiChild).SetAlignment(HorizontalAlignment.Right);
            }
            else
            {

            }
        }
        else
        {

        }
    }

    private void LangUaItem_Click(object sender, EventArgs e)
    {
        SetLanguage("UA");
    }

    private void LangEnItem_Click(object sender, EventArgs e)
    {
        SetLanguage("EN");
    }

    private void SetLanguage(string lang)
    {
        if (lang == "UA")
        {
            fileMenu.Text = "Файл";
            newMenuItem.Text = "Новий";
            saveMenuItem.Text = "Зберегти";
            formatMenu.Text = "Формат";
            fontMenuItem.Text = "Шрифт";
            alignLeftItem.Text = "Вліво";
            alignCenterItem.Text = "По центру";
            alignRightItem.Text = "Вправо";
            langMenu.Text = "Мова";
            insertImageItem.Text = "Зображення";
            syntaxHighlightItem.Text = "Підсвітка С#";
        }
        else if (lang == "EN")
        {
            fileMenu.Text = "File";
            newMenuItem.Text = "New";
            saveMenuItem.Text = "Save";
            formatMenu.Text = "Format";
            fontMenuItem.Text = "Font";
            alignLeftItem.Text = "Left";
            alignCenterItem.Text = "Center";
            alignRightItem.Text = "Right";
            langMenu.Text = "Language";
            insertImageItem.Text = "Image";
            syntaxHighlightItem.Text = "C# Highlight";
        }
        else
        {
            fileMenu.Text = "Файл";
        }
    }

    private void InsertImageItem_Click(object sender, EventArgs e)
    {
        if (this.ActiveMdiChild != null)
        {
            if (this.ActiveMdiChild is ChildForm)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ((ChildForm)this.ActiveMdiChild).InsertImage(ofd.FileName);
                }
                else
                {

                }
            }
            else
            {

            }
        }
        else
        {

        }
    }

    private void SyntaxHighlightItem_Click(object sender, EventArgs e)
    {
        if (this.ActiveMdiChild != null)
        {
            if (this.ActiveMdiChild is ChildForm)
            {
                ((ChildForm)this.ActiveMdiChild).HighlightSyntax();
            }
            else
            {

            }
        }
        else
        {

        }
    }
}