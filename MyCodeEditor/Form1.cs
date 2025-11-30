using System;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyCodeEditor
{
    public partial class Form1 : Form
    {
        // This variable holds the currently opened file path.
        private string currentFilePath = string.Empty;

        // Constructor method for Form1.
        public Form1()
        {
            // Initialize GUI components.
            InitializeComponent();

            // Update the form title when starting.
            this.Text = "MyCodeEditor - New File";
        }

        // ===========================
        // File → New
        // ===========================
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Clear the editor text.
            textBox1.Clear();

            // Reset stored file path.
            currentFilePath = string.Empty;

            // Update the window title.
            this.Text = "MyCodeEditor - New File";
        }

        // ===========================
        // File → Open
        // ===========================
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Create a file-open dialog.
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Allow .txt or all file types.
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

                // When user selects a file:
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Load the file content into the textbox.
                    textBox1.Text = File.ReadAllText(ofd.FileName);

                    // Save this file path.
                    currentFilePath = ofd.FileName;

                    // Update the window title with file name.
                    this.Text = "MyCodeEditor - " + Path.GetFileName(currentFilePath);
                }
            }
        }

        // ===========================
        // File → Save
        // ===========================
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // If no file path exists, perform Save As.
            if (string.IsNullOrEmpty(currentFilePath))
            {
                saveAsToolStripMenuItem_Click(sender, e);
                return;
            }

            // Write the editor text to the existing file.
            File.WriteAllText(currentFilePath, textBox1.Text);
        }

        // ===========================
        // File → Save As
        // ===========================
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Create a Save File dialog.
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                // Allow .txt or all file types.
                sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

                // When user chooses a path:
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Save the text into the chosen file.
                    File.WriteAllText(sfd.FileName, textBox1.Text);

                    // Store the new file path.
                    currentFilePath = sfd.FileName;

                    // Update window title with file name.
                    this.Text = "MyCodeEditor - " + Path.GetFileName(currentFilePath);
                }
            }
        }

        // ===========================
        // File → Exit
        // ===========================
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Close the entire application.
            Application.Exit();
        }

        // ===========================
        // Edit → Cut
        // ===========================
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Cut the selected text.
            textBox1.Cut();
        }

        // ===========================
        // Edit → Copy
        // ===========================
        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Copy selected text.
            textBox1.Copy();
        }

        // ===========================
        // Edit → Paste
        // ===========================
        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Paste clipboard text.
            textBox1.Paste();
        }
    }
}
