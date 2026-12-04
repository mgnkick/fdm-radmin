using System;
using System.Drawing;
using System.Windows.Forms;

namespace FdmServer
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var form = new Form
            {
                Text = "FDM RAdmin — Server",
                StartPosition = FormStartPosition.CenterScreen,
                ClientSize = new Size(620, 280),
                MinimumSize = new Size(540, 260),
                BackColor = Color.FromArgb(246, 248, 253),
                Font = new Font("Segoe UI", 10F)
            };
            var title = new Label
            {
                Text = "СЕРВЕР УЧЁТА И СЕАНСОВ",
                AutoSize = true,
                Left = 24,
                Top = 24,
                ForeColor = Color.FromArgb(43, 69, 185),
                Font = new Font("Segoe UI", 15F, FontStyle.Bold)
            };
            var status = new Label
            {
                Text = "Каркас приложения. Функции удалённой поддержки ещё не реализованы.",
                Left = 24,
                Top = 82,
                Width = 560,
                Height = 48,
                ForeColor = Color.FromArgb(65, 75, 100)
            };
            var note = new Label
            {
                Text = "Это тестовая сборка и не устанавливает соединения с компьютерами.",
                Left = 24,
                Top = 128,
                Width = 560,
                Height = 30,
                ForeColor = Color.FromArgb(130, 138, 158)
            };
            form.Controls.Add(title);
            form.Controls.Add(status);
            form.Controls.Add(note);
            Application.Run(form);
        }
    }
}
