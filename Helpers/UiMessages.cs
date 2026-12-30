using System;
using System.Windows.Forms;

namespace SportsHub.Helpers
{
    /// <summary>
    /// Consistent, user-friendly message boxes.
    /// Database errors are reported in plain language with the short
    /// exception message underneath instead of a raw stack trace.
    /// </summary>
    public static class UiMessages
    {
        // Use in catch blocks: shows "<action> could not be completed"
        // plus the short exception message (e.g. SQL login errors),
        // never a raw stack trace. Title defaults to "SportsHub".
        public static void Error(Exception ex, string action, string title = "SportsHub")
        {
            string detail = ex == null ? "Unknown error." : ex.Message;

            MessageBox.Show(
                action + " could not be completed.\n\n" + detail +
                "\n\nCheck the database connection and try again.",
                title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Success/info popup (e.g. "Product added successfully").
        public static void Info(string message, string title = "SportsHub")
        {
            MessageBox.Show(message, title,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warning(string message, string title = "SportsHub")
        {
            MessageBox.Show(message, title,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Yes/No question; returns true only for Yes. Used before
        // destructive actions (delete product/review, reject shop...).
        public static bool Confirm(string question, string title = "Confirm")
        {
            return MessageBox.Show(question, title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
