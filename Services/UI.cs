// File: Services/UI.cs
// Advanced console UI helper — colors, banners, prompts, toasts, tables
using System;
using System.Collections.Generic;
namespace Project
{
    public enum ToastType { Success, Error, Warning, Info }

    public static class UI
    {
        // ── Color theme ───────────────────────────────────────────
        private static ConsoleColor ToastColor(ToastType t) => t switch
        {
            ToastType.Success => ConsoleColor.Green,
            ToastType.Error   => ConsoleColor.Red,
            ToastType.Warning => ConsoleColor.Yellow,
            ToastType.Info    => ConsoleColor.Cyan,
            _                 => ConsoleColor.White
        };
        private static string ToastIcon(ToastType t) => t switch
        {
            ToastType.Success => "[OK] ",
            ToastType.Error   => "[ERR]",
            ToastType.Warning => "[WRN]",
            ToastType.Info    => "[INF]",
            _                 => "     "
        };

        // ── Toast notification ────────────────────────────────────
        public static void Toast(string message, ToastType type)
        {
            Console.WriteLine();
            Console.ForegroundColor = ToastColor(type);
            Console.WriteLine($"  {ToastIcon(type)}  {message}");
            Console.ResetColor();
            Console.WriteLine();
        }

        // ── Colored write ─────────────────────────────────────────
        public static void Write(string text, ConsoleColor color,
            bool newLine = true, string prefix = "  ")
        {
            Console.ForegroundColor = color;
            if (newLine) Console.WriteLine(prefix + text);
            else         Console.Write(prefix + text);
            Console.ResetColor();
        }

        public static void Muted(string text)  => Write(text, ConsoleColor.DarkGray);
        public static void Accent(string text) => Write(text, ConsoleColor.Cyan);

        // ── Screen banner ─────────────────────────────────────────
        public static void Banner(string title, string subtitle = "")
        {
            Console.Clear();
            const int W = 66;
            string top = new string('═', W);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine($"  ╔{top}╗");
            Console.WriteLine($"  ║  {"SRPMS  |  Student Registration & Profile Management System".PadRight(W - 2)}║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  ║  {title.PadRight(W - 2)}║");
            if (!string.IsNullOrWhiteSpace(subtitle))
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"  ║  {subtitle.PadRight(W - 2)}║");
            }
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"  ╚{top}╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        // ── Section divider ───────────────────────────────────────
        public static void Divider(string label = "")
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            if (string.IsNullOrEmpty(label))
                Console.WriteLine($"  {new string('-', 66)}");
            else
            {
                int dashes = Math.Max(0, 62 - label.Length);
                Console.WriteLine($"  --- {label} {new string('-', dashes)}");
            }
            Console.ResetColor();
        }

        // ── Field prompt with inline hint ─────────────────────────
        public static string Prompt(string label, string hint = "", bool isPassword = false)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"  {label,-32}");
            if (!string.IsNullOrEmpty(hint))
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($" ({hint})".PadRight(28));
            }
            else Console.Write("".PadRight(28));
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(": ");
            Console.ResetColor();
            return isPassword ? ReadPassword() : (Console.ReadLine()?.Trim() ?? "");
        }

        // ── Masked password input ─────────────────────────────────
        public static string ReadPassword()
        {
            string pass = "";
            ConsoleKeyInfo key;
            while ((key = Console.ReadKey(intercept: true)).Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
                { pass = pass[..^1]; Console.Write("\b \b"); }
                else if (key.Key != ConsoleKey.Backspace)
                { pass += key.KeyChar; Console.Write("*"); }
            }
            Console.WriteLine();
            return pass;
        }

        // ── Menu renderer ─────────────────────────────────────────
        public static void Menu(string title, List<(string key, string label)> items,
            ConsoleColor titleColor = ConsoleColor.Blue)
        {
            const int W = 52;
            Console.ForegroundColor = titleColor;
            int dashLen = Math.Max(0, W - title.Length - 2);
            Console.WriteLine($"  +-- {title} {new string('-', dashLen)}+");
            foreach (var (k, lbl) in items)
            {
                Console.ForegroundColor = k == "0" ? ConsoleColor.DarkYellow : ConsoleColor.White;
                string row = $"  {k,2}.  {lbl}";
                int pad = W + 4 - row.Length;
                Console.WriteLine($"{row}{" ".PadRight(pad > 0 ? pad : 1)}|");
            }
            Console.ForegroundColor = titleColor;
            Console.WriteLine($"  +{new string('-', W + 2)}+");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("  Choose: ");
            Console.ResetColor();
        }

        // ── Confirm (Y/N) ─────────────────────────────────────────
        public static bool Confirm(string message, ConsoleColor color = ConsoleColor.Yellow)
        {
            Console.ForegroundColor = color;
            Console.Write($"  {message} (Y/N): ");
            Console.ResetColor();
            string ans = Console.ReadLine()?.Trim().ToUpper() ?? "";
            return ans == "Y" || ans == "YES";
        }

        // ── Press any key ─────────────────────────────────────────
        public static void PressAnyKey(string msg = "Press any key to continue...")
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n  {msg}");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        // ── Student listing table (paginated list view) ───────────
        // Proper fixed-width tabular layout with all columns visible
        public static void PrintStudentTable(List<Student> students, int page = 0, int totalPages = 0)
        {
            // Column widths
            const int C0 = 4;   // #
            const int C1 = 18;  // Student ID
            const int C2 = 22;  // Name
            const int C3 = 28;  // Email
            const int C4 = 12;  // Phone
            const int C5 = 10;  // Status

            int total = C0 + C1 + C2 + C3 + C4 + C5 + 12; // separators
            string sep = "  +" + new string('-', total) + "+";

            string HdrCol(string txt, int w) => txt.PadRight(w);
            string DataCol(string txt, int w) => (txt.Length > w ? txt[..w] : txt).PadRight(w);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(sep);
            Console.ResetColor();

            // Header row
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(
                $"  | {HdrCol("#",    C0)} | {HdrCol("Student ID", C1)} | {HdrCol("Name", C2)} | " +
                $"{HdrCol("Email", C3)} | {HdrCol("Phone", C4)} | {HdrCol("Status", C5)} |");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(sep);
            Console.ResetColor();

            // Data rows
            for (int i = 0; i < students.Count; i++)
            {
                var s    = students[i];
                bool inac = s.Status == StudentStatus.Inactive;
                string badge = inac ? "[INACTIVE]" : "ACTIVE";

                Console.ForegroundColor = inac ? ConsoleColor.DarkGray : ConsoleColor.White;
                Console.Write(
                    $"  | {DataCol((i + 1).ToString(), C0)} | {DataCol(s.StudentId, C1)} | " +
                    $"{DataCol(s.Name, C2)} | {DataCol(s.Email, C3)} | {DataCol(s.Phone, C4)} | ");
                Console.ForegroundColor = inac ? ConsoleColor.DarkYellow : ConsoleColor.Green;
                Console.Write(badge.PadRight(C5));
                Console.ResetColor();
                Console.WriteLine(" |");
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(sep);
            Console.ResetColor();
            if (page > 0)
                Console.WriteLine($"  Showing page {page} of {totalPages}   |   [INACTIVE] = deactivated accounts");
            Console.WriteLine();
        }

        // ── Full student detail view (admin view of any student) ──
        // Shows ALL fields in a fixed-width two-column table
        public static void PrintStudentDetail(Student s, bool pwdChanged)
        {
            const int W = 60;
            string top = new string('=', W);
            string mid = new string('-', W);

            string Row(string label, string value)
            {
                int maxVal = W - label.Length - 4;
                string val = value.Length > maxVal ? value[..maxVal] : value;
                string content = $"  {label,-18} {val}";
                int pad = W + 2 - content.Length;
                return $"  |{content}{" ".PadRight(pad > 0 ? pad : 0)}|";
            }

            var addr = s.Address;
            string pwdNote = pwdChanged ? "Changed by student" : "Set by admin (not yet changed)";

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n  +{top}+");
            Console.WriteLine($"  |{"  STUDENT FULL DETAILS".PadRight(W + 2)}|");
            Console.WriteLine($"  +{top}+");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  |{"  PERSONAL INFORMATION".PadRight(W + 2)}|");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  +{mid}+");
            Console.ResetColor();
            Console.WriteLine(Row("Student ID      :", s.StudentId));
            Console.WriteLine(Row("Full Name       :", s.Name));
            Console.WriteLine(Row("Date of Birth   :", $"{s.DateOfBirth:yyyy-MM-dd}"));
            Console.WriteLine(Row("Age             :", $"{s.Age} years"));
            Console.WriteLine(Row("Email           :", s.Email));
            Console.WriteLine(Row("Phone           :", s.Phone));
            Console.WriteLine(Row("Status          :", s.IsActive() ? "ACTIVE" : "INACTIVE"));
            Console.WriteLine(Row("Registered On   :", s.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss")));
            Console.WriteLine(Row("Password Status :", pwdNote));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  +{mid}+");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  |{"  ADDRESS".PadRight(W + 2)}|");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  +{mid}+");
            Console.ResetColor();
            Console.WriteLine(Row("Street          :", addr.Street));
            Console.WriteLine(Row("City            :", addr.City));
            Console.WriteLine(Row("State           :", addr.State));
            Console.WriteLine(Row("Pin Code        :", addr.PinCode));
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  +{top}+");
            Console.ResetColor();
            Console.WriteLine();
        }

        // ── Startup splash ────────────────────────────────────────
        public static void Splash()
        {
            Console.Clear();
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
            Console.WriteLine(@"   +---------------------------------------------------------+");
            Console.WriteLine(@"   |   SRPMS — Student Registration & Profile Management    |");
            Console.WriteLine(@"   |                  System  v2.0  |  C# OOP               |");
            Console.WriteLine(@"   +---------------------------------------------------------+");
            Console.WriteLine();
            Console.ResetColor();
            System.Threading.Thread.Sleep(400);
        }

        // ── Password rules hint ───────────────────────────────────
        public static void PrintPasswordRules()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Password rules:");
            Console.WriteLine("    - Minimum 8 characters");
            Console.WriteLine("    - At least 1 digit (0-9)");
            Console.WriteLine("    - At least 1 special character (@, #, $, ! etc.)");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
