// File: Services/Program.cs
// SRPMS — Main entry point | All menus and flows
// OOP Concepts: Array of Objects (List<BaseUser>), Polymorphism, Anonymous Object
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Project
{
    class Program
    {
        private static StudentService                  _service  = new StudentService();
        private static AdminUser?                      _admin    = null;
        private static Dictionary<string, StudentUser> _userMap  =
            new Dictionary<string, StudentUser>(StringComparer.OrdinalIgnoreCase);
        // Array of objects for Polymorphism
        private static List<BaseUser> _allUsers = new List<BaseUser>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            UI.Splash();
            SeedDemoData();
            RunMainLoop();
        }

        // ── Seed ─────────────────────────────────────────────────
        static void SeedDemoData()
        {
            _admin = new AdminUser("ADM-001", "Mr Deva Ganeshwar", "admin@srpms.edu",
                                    "admin", "Admin@123", _service);
            _allUsers.Add(_admin);

            AddDemoStudent("Banner Jee",       "2004-10-13", "bannerjee@gmail.com",  "9876543210",
                           "12 MG Road",    "Chennai",    "Tamil Nadu", "600001", "Banner@12345");
            AddDemoStudent("Bharath Kumar",    "2004-09-12", "bharath@gmail.com",    "8765432109",
                           "45 Anna Nagar", "Coimbatore", "Tamil Nadu", "641001", "Bharath@123");
            AddDemoStudent("Lokesh Kanagaraj", "2004-10-01", "lokesh@gmail.com",     "7654321098",
                           "78 RS Puram",   "Coimbatore", "Tamil Nadu", "641002", "Lokesh@123");
            AddDemoStudent("Priya Sharma",     "2003-06-15", "priya@gmail.com",      "9500011111",
                           "22 Velachery",  "Chennai",    "Tamil Nadu", "600042", "Priya@2024");
            AddDemoStudent("Arjun Mehta",      "2005-03-20", "arjun@gmail.com",      "9400022222",
                           "10 Indiranagar","Bangalore",  "Karnataka",  "560038", "Arjun@2024");

            UI.Toast($"Demo data loaded: 1 admin + {_service.TotalStudents} students.", ToastType.Info);
            System.Threading.Thread.Sleep(600);
        }

        static void AddDemoStudent(string name, string dob, string email, string phone,
                                    string street, string city, string state, string pin, string pwd)
        {
            try
            {
                var s  = _service.AddStudent(name, dob, email, phone, street, city, state, pin, "admin");
                var su = new StudentUser(s, pwd, _service);
                _userMap[s.StudentId] = su;
                _allUsers.Add(su);
            }
            catch (Exception ex) { UI.Toast($"Seed error: {ex.Message}", ToastType.Warning); }
        }

        // ══════════════════════════════════════════════════════════
        //  MAIN LOOP — Login: 1=Login  2=Exit
        //  Single login screen routes to Admin or Student dashboard
        //  based on credentials entered
        // ══════════════════════════════════════════════════════════
        static void RunMainLoop()
        {
            while (true)
            {
                UI.Banner("MAIN MENU", "Enter your credentials to login — system will route you automatically");
                UI.Menu("SRPMS", new List<(string, string)>
                {
                    ("1", "Login"),
                    ("2", "Exit Application")
                });

                string choice = Console.ReadLine()?.Trim() ?? "";
                switch (choice)
                {
                    case "1":
                        try { UnifiedLogin(); }
                        catch (SRPMSException ex) { UI.Toast(ex.Message, ToastType.Error); }
                        catch (Exception ex)      { UI.Toast($"Unexpected error: {ex.Message}", ToastType.Error); }
                        break;
                    case "2":
                        UI.Banner("GOODBYE");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("  Thank you for using SRPMS. Goodbye!\n");
                        Console.ResetColor();
                        return;
                    default:
                        UI.Toast("Invalid option. Enter 1 to Login or 2 to Exit.", ToastType.Error);
                        break;
                }
            }
        }

        // ── Unified Login — one screen, routes by credential match ─
        static void UnifiedLogin()
        {
            UI.Banner("LOGIN", "Enter your username/ID and password. System routes you automatically.");
            string inputUser = UI.Prompt("Username / Student ID", "admin  OR  STU-2025-0001  OR  email");
            string inputPass = UI.Prompt("Password",              "hidden", isPassword: true);

            if (string.IsNullOrWhiteSpace(inputUser) || string.IsNullOrWhiteSpace(inputPass))
                throw new AuthenticationException("Username and password cannot be empty.");

            // 1. Check if admin
            if (inputUser.Equals(_admin!.Username, StringComparison.OrdinalIgnoreCase))
            {
                if (!_admin.Login(inputPass))
                    throw new AuthenticationException("Invalid username or password.");
                UI.Toast($"Welcome, {_admin.FullName}! Redirecting to Admin Dashboard...", ToastType.Success);
                System.Threading.Thread.Sleep(400);
                AdminDashboard();
                return;
            }

            // 2. Check student by ID, email, or username
            StudentUser? su = _userMap.Values.FirstOrDefault(u =>
                u.StudentRef.StudentId.Equals(inputUser, StringComparison.OrdinalIgnoreCase)
                || u.StudentRef.Email.Equals(inputUser,  StringComparison.OrdinalIgnoreCase)
                || u.Username.Equals(inputUser,          StringComparison.OrdinalIgnoreCase));

            if (su == null)
                throw new AuthenticationException("Invalid username or password.");
            if (!su.StudentRef.IsActive())
                throw new AuthenticationException("Your account has been deactivated. Contact the admin.");
            if (!su.Login(inputPass))
                throw new AuthenticationException("Invalid username or password.");

            su.RecordLogin();
            UI.Toast($"Welcome, {su.StudentRef.Name}! Redirecting to Student Dashboard...", ToastType.Success);

            // Force password change on first login
            if (!su.HasChangedPassword)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [NOTICE] You are using a temporary password set by the administrator.");
                Console.WriteLine("  [NOTICE] You must change your password before continuing.");
                Console.ResetColor();
                Console.WriteLine();
                ForcePasswordChange(su);
            }

            System.Threading.Thread.Sleep(300);
            StudentDashboard(su);
        }

        static void ForcePasswordChange(StudentUser su)
        {
            UI.Banner("MANDATORY PASSWORD CHANGE",
                "Your temporary password must be changed before you can access the system.");
            UI.PrintPasswordRules();

            while (true)
            {
                string oldPass = UI.Prompt("Current (temp) Password", "hidden", isPassword: true);
                string newPass = UI.Prompt("New Password",             "hidden", isPassword: true);
                string confirm = UI.Prompt("Confirm New Password",     "hidden", isPassword: true);

                if (newPass != confirm)
                { UI.Toast("Passwords do not match. Please try again.", ToastType.Error); continue; }
                try
                {
                    su.ChangePassword(oldPass, newPass);
                    UI.Toast("Password changed. You now have full access to your account.", ToastType.Success);
                    System.Threading.Thread.Sleep(500);
                    return;
                }
                catch (SRPMSException ex) { UI.Toast(ex.Message, ToastType.Error); }
            }
        }

        // ══════════════════════════════════════════════════════════
        //  ADMIN DASHBOARD  (options 0-9 + Report = 10)
        // ══════════════════════════════════════════════════════════
        static void AdminDashboard()
        {
            while (true)
            {
                UI.Banner(
                    $"ADMIN DASHBOARD  |  {_admin!.FullName}",
                    $"Students: {_service.TotalStudents}  |  IDs Generated: {StudentIDGenerator.GetInstance().CurrentCount}");

                UI.Menu("STUDENT MANAGEMENT", new List<(string, string)>
                {
                    ("1",  "Register New Student"),
                    ("2",  "View All Students  (Paginated)"),
                    ("3",  "Search Students"),
                    ("4",  "Update Student Field"),
                    ("5",  "Deactivate Student Account"),
                    ("6",  "Reactivate Student Account"),
                    ("7",  "Delete Student Record  [PERMANENT]"),
                    ("8",  "View Student Change History"),
                    ("9",  "Generate Student Report  (saves .txt file)"),
                    ("10", "View My Profile"),
                    ("0",  "Logout")
                });

                string c = Console.ReadLine()?.Trim() ?? "";
                try
                {
                    switch (c)
                    {
                        case "1":  RegisterStudent();   break;
                        case "2":  ListAllStudents();   break;
                        case "3":  SearchStudents();    break;
                        case "4":  UpdateField();       break;
                        case "5":  DeactivateStudent(); break;
                        case "6":  ReactivateStudent(); break;
                        case "7":  DeleteStudent();     break;
                        case "8":  ViewHistory();       break;
                        case "9":  GenerateReport();    break;
                        case "10": _admin.ViewProfile(); UI.PressAnyKey(); break;
                        case "0":
                            if (UI.Confirm("Are you sure you want to logout?"))
                            { _admin.Logout(); return; }
                            break;
                        default:
                            UI.Toast("Invalid option. Enter a number between 0 and 10.", ToastType.Error);
                            break;
                    }
                }
                catch (SRPMSException ex) { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); }
                catch (Exception ex)      { UI.Toast($"Unexpected error: {ex.Message}", ToastType.Error); UI.PressAnyKey(); }
            }
        }

        // ══════════════════════════════════════════════════════════
        //  STUDENT DASHBOARD
        // ══════════════════════════════════════════════════════════
        static void StudentDashboard(StudentUser su)
        {
            while (true)
            {
                string loginInfo = su.LastLogin == DateTime.MinValue
                    ? "First session"
                    : su.LastLogin.ToString("yyyy-MM-dd HH:mm");

                UI.Banner(
                    $"STUDENT DASHBOARD  |  {su.StudentRef.Name}",
                    $"ID: {su.StudentRef.StudentId}  |  Last Login: {loginInfo}");

                UI.Menu("MY ACCOUNT", new List<(string, string)>
                {
                    ("1", "View My Profile"),
                    ("2", "Update My Contact Info  (email & phone)"),
                    ("3", "Change My Password"),
                    ("4", "View My Change History"),
                    ("0", "Logout")
                });

                string c = Console.ReadLine()?.Trim() ?? "";
                try
                {
                    switch (c)
                    {
                        case "1": su.ViewProfile(); UI.PressAnyKey(); break;
                        case "2": StudentUpdateContact(su);  break;
                        case "3": StudentChangePassword(su); break;
                        case "4": su.ViewHistory(); UI.PressAnyKey(); break;
                        case "0":
                            if (UI.Confirm("Are you sure you want to logout?"))
                            { su.Logout(); return; }
                            break;
                        default:
                            UI.Toast("Invalid option. Enter 0-4.", ToastType.Error);
                            break;
                    }
                }
                catch (SRPMSException ex) { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); }
                catch (Exception ex)      { UI.Toast($"Unexpected error: {ex.Message}", ToastType.Error); UI.PressAnyKey(); }
            }
        }

        // ══════════════════════════════════════════════════════════
        //  ADMIN ACTIONS
        // ══════════════════════════════════════════════════════════

        // ── 1. Register ───────────────────────────────────────────
        static void RegisterStudent()
        {
            UI.Banner("REGISTER NEW STUDENT", "Type 'back' at any prompt to cancel.");
            UI.Divider("PERSONAL DETAILS");

            // Name
            string name = PromptWithRetry("Full Name",
                "2-50 chars, letters & spaces", Validator.ValidateName);
            if (name == "back") { UI.Toast("Registration cancelled.", ToastType.Warning); return; }

            // DOB
            string dob = PromptWithRetry("Date of Birth",
                "YYYY-MM-DD, age must be 15+",
                v => Validator.ValidateDateOfBirth(v).ToString("yyyy-MM-dd"));
            if (dob == "back") { UI.Toast("Registration cancelled.", ToastType.Warning); return; }

            // Email — validate format + live uniqueness check
            string email = PromptWithRetry("Email Address",
                "e.g. name@gmail.com",
                v => {
                    string validated = Validator.ValidateEmail(v);
                    if (_service.IsEmailTaken(validated))
                        throw new DuplicateRecordException($"Email already exists: {validated}");
                    return validated;
                });
            if (email == "back") { UI.Toast("Registration cancelled.", ToastType.Warning); return; }

            // Phone — validate format + live uniqueness check AT INPUT TIME
            string phone = PromptWithRetry("Phone Number",
                "10 digits only, no spaces or symbols",
                v => {
                    string validated = Validator.ValidatePhone(v);
                    if (_service.IsPhoneTaken(validated))
                        throw new DuplicateRecordException($"Phone number already exists: {validated}. Each student must have a unique phone.");
                    return validated;
                });
            if (phone == "back") { UI.Toast("Registration cancelled.", ToastType.Warning); return; }

            Console.WriteLine();
            UI.Divider("ADDRESS");

            string street = PromptWithRetry("Street",
                "e.g. 12 Gandhi Road", v => Validator.ValidateNotEmpty(v, "Street"));
            if (street == "back") { UI.Toast("Registration cancelled.", ToastType.Warning); return; }

            string city = PromptWithRetry("City",
                "e.g. Chennai", v => Validator.ValidateNotEmpty(v, "City"));
            if (city == "back") { UI.Toast("Registration cancelled.", ToastType.Warning); return; }

            string state = PromptWithRetry("State",
                "e.g. Tamil Nadu", v => Validator.ValidateNotEmpty(v, "State"));
            if (state == "back") { UI.Toast("Registration cancelled.", ToastType.Warning); return; }

            string pin = PromptWithRetry("Pin Code",
                "exactly 6 digits", Validator.ValidatePinCode);
            if (pin == "back") { UI.Toast("Registration cancelled.", ToastType.Warning); return; }

            Console.WriteLine();
            UI.Divider("INITIAL PASSWORD  (Admin sets once — student must change on first login)");
            UI.PrintPasswordRules();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  [NOTE] This is a temporary password. The student MUST change it on first login.");
            Console.ResetColor();
            Console.WriteLine();
            string pass = PromptPasswordWithRetry();

            // Anonymous object preview (OOP concept)
            var preview = new { Name = name, Email = email, Phone = phone, Pin = pin };
            Console.WriteLine();
            UI.Divider("REGISTRATION PREVIEW");

            // Tabular preview
            Console.ForegroundColor = ConsoleColor.DarkGray;
            string pline = new string('-', 52);
            Console.WriteLine($"  +{pline}+");
            Console.ResetColor();
            PrintPreviewRow("Full Name",    preview.Name);
            PrintPreviewRow("Date of Birth",dob);
            PrintPreviewRow("Email",        preview.Email);
            PrintPreviewRow("Phone",        preview.Phone);
            PrintPreviewRow("Street",       street);
            PrintPreviewRow("City",         city);
            PrintPreviewRow("State",        state);
            PrintPreviewRow("Pin Code",     preview.Pin);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  +{pline}+");
            Console.ResetColor();
            Console.WriteLine();

            if (!UI.Confirm("Confirm registration?"))
            { UI.Toast("Registration cancelled.", ToastType.Warning); return; }

            try
            {
                var student = _admin!.RegisterStudent(name, dob, email, phone, street, city, state, pin);
                var su      = new StudentUser(student, pass, _service);
                _userMap[student.StudentId] = su;
                _allUsers.Add(su);

                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                string bline = new string('=', 54);
                Console.WriteLine($"  +{bline}+");
                Console.WriteLine($"  | {"STUDENT REGISTERED SUCCESSFULLY!".PadRight(52)} |");
                Console.WriteLine($"  | {("  Student ID : " + student.StudentId).PadRight(52)} |");
                Console.WriteLine($"  | {("  Username   : " + su.Username).PadRight(52)} |");
                Console.WriteLine($"  | {"  Password   : Temporary (student must change on 1st login)".PadRight(52)} |");
                Console.WriteLine($"  +{bline}+");
                Console.ResetColor();
            }
            catch (DuplicateRecordException ex)
            { UI.Toast(ex.Message, ToastType.Error); }

            UI.PressAnyKey();
        }

        static void PrintPreviewRow(string label, string value)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  | ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"{label,-18}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($" : {value}");
            int pad = 52 - label.Length - value.Length - 3;
            Console.Write(" ".PadRight(pad > 0 ? pad : 0));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("|");
            Console.ResetColor();
        }

        // ── 2. List All Students ──────────────────────────────────
        static void ListAllStudents()
        {
            int page = 1;
            SortField sort = SortField.Id;

            while (true)
            {
                UI.Banner(
                    $"ALL STUDENTS  |  Page {page} of {_admin!.TotalPages}",
                    $"Total: {_service.TotalStudents}  |  Sort: {sort}  |  [INACTIVE]=Deactivated");

                if (_service.TotalStudents == 0)
                { UI.Toast("No students registered yet.", ToastType.Info); UI.PressAnyKey(); return; }

                UI.Divider("N=Next Page  P=Prev Page  S=Sort by ID  A=Sort by Name  0=Back");
                var students = _admin.GetPage(page, sort);
                UI.PrintStudentTable(students, page, _admin.TotalPages);

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("  Choice: ");
                Console.ResetColor();
                string nav = Console.ReadLine()?.Trim().ToUpper() ?? "";

                switch (nav)
                {
                    case "0": return;
                    case "N": if (page < _admin.TotalPages) page++; else UI.Toast("Already on last page.", ToastType.Warning); break;
                    case "P": if (page > 1) page--; else UI.Toast("Already on first page.", ToastType.Warning); break;
                    case "S": sort = SortField.Id;   break;
                    case "A": sort = SortField.Name; break;
                    default:  UI.Toast("Use N/P to navigate, S/A to sort, 0 to go back.", ToastType.Warning); break;
                }
            }
        }

        // ── 3. Search ─────────────────────────────────────────────
        static void SearchStudents()
        {
            while (true)
            {
                UI.Banner("SEARCH STUDENTS");
                UI.Menu("SEARCH BY", new List<(string, string)>
                {
                    ("1", "Student ID  (exact match)"),
                    ("2", "Name        (partial, case-insensitive)"),
                    ("3", "Email       (partial)"),
                    ("4", "Phone Number"),
                    ("0", "Back to Admin Menu")
                });

                string type = Console.ReadLine()?.Trim() ?? "";
                if (type == "0") return;
                if (!new[] {"1","2","3","4"}.Contains(type))
                { UI.Toast("Invalid option. Enter 1-4 or 0.", ToastType.Error); continue; }

                string label = type switch
                {
                    "1" => "Student ID", "2" => "Name",
                    "3" => "Email",      "4" => "Phone",
                    _   => "Query"
                };
                string q = UI.Prompt(label, "Search term");
                if (string.IsNullOrWhiteSpace(q))
                { UI.Toast("Search term cannot be empty.", ToastType.Error); continue; }

                var results = _admin!.SearchStudents(q);
                if (results.Count == 0)
                    UI.Toast($"No students found matching '{q}'.", ToastType.Info);
                else
                {
                    Console.WriteLine();
                    UI.Divider($"RESULTS -- {results.Count} record(s) found for '{q}'");
                    UI.PrintStudentTable(results);
                }
                UI.PressAnyKey();
            }
        }

        // ── 4. Update Field ───────────────────────────────────────
        static void UpdateField()
        {
            UI.Banner("UPDATE STUDENT FIELD", "Note: Name is permanently fixed and cannot be changed.");

            string id = PromptWithRetry("Student ID", "e.g. STU-2025-0001",
                v => { _service.GetById(v); return v; });
            if (id == "back") return;

            Student student;
            try { student = _service.GetById(id); }
            catch (RecordNotFoundException ex)
            { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); return; }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n  Student: {student.Name} ({student.StudentId}) -- {student.StatusBadge}\n");
            Console.ResetColor();

            UI.Menu("FIELD TO UPDATE", new List<(string, string)>
            {
                ("1", "Date of Birth  (YYYY-MM-DD)"),
                ("2", "Email Address"),
                ("3", "Phone Number"),
                ("4", "Street"),
                ("5", "City"),
                ("6", "State"),
                ("7", "Pin Code"),
                ("0", "Back")
            });

            string fc = Console.ReadLine()?.Trim() ?? "";
            string field = fc switch
            {
                "1" => "dob", "2" => "email", "3" => "phone",
                "4" => "street", "5" => "city", "6" => "state", "7" => "pincode",
                "0" => "", _ => "?"
            };
            if (field == "" || field == "?")
            { if (field == "?") UI.Toast("Invalid choice.", ToastType.Error); return; }

            string hint = fc switch
            {
                "1" => "YYYY-MM-DD, age >= 15", "2" => "name@gmail.com",
                "3" => "10 digits only",         "4" => "Street address",
                "5" => "City name",              "6" => "State name",
                "7" => "6 digits",               _ => ""
            };

            // For email/phone, also run live duplicate check during update
            string newVal = PromptWithRetry($"New value for {field}", hint, v => {
                if (field == "email") {
                    string ve = Validator.ValidateEmail(v);
                    if (_service.IsEmailTaken(ve, student.StudentId))
                        throw new DuplicateRecordException($"Email already in use by another account.");
                    return ve;
                }
                if (field == "phone") {
                    string vp = Validator.ValidatePhone(v);
                    if (_service.IsPhoneTaken(vp, student.StudentId))
                        throw new DuplicateRecordException($"Phone number already in use by another account.");
                    return vp;
                }
                if (string.IsNullOrWhiteSpace(v)) throw new ValidationException("Value cannot be empty.");
                return v;
            });

            _admin!.UpdateStudentProfile(id, field, newVal);
            UI.Toast($"Field '{field}' updated. Audit log created.", ToastType.Success);
            UI.PressAnyKey();
        }

        // ── 5. Deactivate ─────────────────────────────────────────
        static void DeactivateStudent()
        {
            UI.Banner("DEACTIVATE STUDENT ACCOUNT");
            string id = UI.Prompt("Student ID", "e.g. STU-2025-0001");
            Student student;
            try { student = _service.GetById(id); }
            catch (RecordNotFoundException ex)
            { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); return; }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n  Student: {student.Name} ({student.StudentId}) -- Currently: {student.StatusBadge}\n");
            Console.ResetColor();
            UI.Write("[WARNING] Deactivating will immediately block all login access.", ConsoleColor.Yellow);

            if (!UI.Confirm("Are you sure?", ConsoleColor.Yellow))
            { UI.Toast("Deactivation cancelled.", ToastType.Warning); UI.PressAnyKey(); return; }

            _admin!.DeactivateStudent(id);
            UI.Toast($"{student.Name} ({id}) deactivated. Appears as [INACTIVE] in all listings.", ToastType.Success);
            UI.PressAnyKey();
        }

        // ── 6. Reactivate ─────────────────────────────────────────
        static void ReactivateStudent()
        {
            UI.Banner("REACTIVATE STUDENT ACCOUNT");
            string id = UI.Prompt("Student ID", "e.g. STU-2025-0001");
            Student student;
            try { student = _service.GetById(id); }
            catch (RecordNotFoundException ex)
            { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); return; }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n  Student: {student.Name} ({student.StudentId}) -- Currently: {student.StatusBadge}\n");
            Console.ResetColor();

            if (!UI.Confirm("Confirm reactivation?"))
            { UI.Toast("Reactivation cancelled.", ToastType.Warning); UI.PressAnyKey(); return; }

            _admin!.ReactivateStudent(id);
            UI.Toast($"{student.Name} ({id}) is now ACTIVE. Login access restored.", ToastType.Success);
            UI.PressAnyKey();
        }

        // ── 7. Delete ─────────────────────────────────────────────
        static void DeleteStudent()
        {
            UI.Banner("DELETE STUDENT RECORD  -- PERMANENT");
            UI.Write("[WARNING] This action is PERMANENT and CANNOT be undone.", ConsoleColor.Red);
            UI.Write("          Audit logs are retained for traceability.", ConsoleColor.DarkGray);
            Console.WriteLine();

            string id = UI.Prompt("Student ID to delete", "e.g. STU-2025-0001");
            Student student;
            try { student = _service.GetById(id); }
            catch (RecordNotFoundException ex)
            { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); return; }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  Student: {student.Name} ({student.StudentId}) -- {student.StatusBadge}\n");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("  Type 'DELETE' to confirm, or press Enter to cancel: ");
            Console.ResetColor();
            string confirm = Console.ReadLine()?.Trim() ?? "";

            if (confirm != "DELETE")
            { UI.Toast("Deletion cancelled.", ToastType.Warning); UI.PressAnyKey(); return; }

            _admin!.DeleteStudent(id);
            _userMap.Remove(id);
            UI.Toast($"{student.Name} ({id}) permanently deleted. Audit logs retained.", ToastType.Success);
            UI.PressAnyKey();
        }

        // ── 8. View History ───────────────────────────────────────
        static void ViewHistory()
        {
            UI.Banner("STUDENT CHANGE HISTORY");
            string id = UI.Prompt("Student ID", "e.g. STU-2025-0001");
            try { _service.GetById(id); }
            catch (RecordNotFoundException ex)
            { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); return; }
            _admin!.ViewStudentHistory(id);
            UI.PressAnyKey();
        }

        // ── 9. Generate Report ────────────────────────────────────
        static void GenerateReport()
        {
            UI.Banner("GENERATE STUDENT REPORT",
                "Generates a full .txt report file with all details + audit log");
            UI.Divider("Enter student details to generate report");

            // Step 1: Student ID
            string id = UI.Prompt("Student ID", "e.g. STU-2025-0001");
            Student student;
            try { student = _service.GetById(id); }
            catch (RecordNotFoundException ex)
            { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); return; }

            // Step 2: Verify name matches (trainer requirement)
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n  Student Found: {student.Name} ({student.StudentId})\n");
            Console.ResetColor();

            string enteredName = UI.Prompt("Confirm Student Name", "must match exactly");
            if (!enteredName.Equals(student.Name, StringComparison.OrdinalIgnoreCase))
            {
                UI.Toast("Name does not match the student record. Report not generated.", ToastType.Error);
                UI.PressAnyKey();
                return;
            }

            // Step 3: Confirmation
            Console.WriteLine();
            UI.Divider("REPORT WILL INCLUDE");
            Console.WriteLine("  - Full personal details (ID, Name, DOB, Email, Phone, Status)");
            Console.WriteLine("  - Complete address (Street, City, State, Pin Code)");
            Console.WriteLine("  - Registration date & account information");
            Console.WriteLine("  - Complete audit/change history (newest first)");
            Console.WriteLine("  - Password status");
            Console.WriteLine();

            if (!UI.Confirm("Generate report for this student?"))
            { UI.Toast("Report generation cancelled.", ToastType.Warning); UI.PressAnyKey(); return; }

            try
            {
                // Get password changed status
                bool pwdChanged = _userMap.ContainsKey(id) && _userMap[id].HasChangedPassword;

                // Get audit history
                var history = _service.GetHistoryForStudent(id);

                // Generate report file
                string filePath = ReportService.GenerateStudentReport(
                    student, history, pwdChanged, _admin!.Username);

                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                string rline = new string('=', 66);
                Console.WriteLine($"  +{rline}+");
                Console.WriteLine($"  | {"REPORT GENERATED SUCCESSFULLY!".PadRight(64)} |");
                Console.WriteLine($"  | {"".PadRight(64)} |");
                Console.WriteLine($"  | {"File: " + Path.GetFileName(filePath),-64} |");
                Console.WriteLine($"  | {"Path: " + filePath,-64} |");
                Console.WriteLine($"  | {"".PadRight(64)} |");
                Console.WriteLine($"  | {"The file has been saved to the 'Reports' folder".PadRight(64)} |");
                Console.WriteLine($"  | {"next to the application executable.".PadRight(64)} |");
                Console.WriteLine($"  +{rline}+");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                UI.Toast($"Failed to generate report: {ex.Message}", ToastType.Error);
            }

            UI.PressAnyKey();
        }

        // ══════════════════════════════════════════════════════════
        //  STUDENT ACTIONS
        // ══════════════════════════════════════════════════════════
        static void StudentUpdateContact(StudentUser su)
        {
            UI.Banner("UPDATE MY CONTACT INFO",
                "Only Email and Phone can be changed. Name is permanently fixed.");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  Current Email : {su.StudentRef.Email}");
            Console.WriteLine($"  Current Phone : {su.StudentRef.Phone}");
            Console.WriteLine();
            Console.ResetColor();

            string newEmail = UI.Prompt("New Email", "press ENTER to keep current");
            string newPhone = UI.Prompt("New Phone", "10 digits, press ENTER to keep current");

            if (string.IsNullOrWhiteSpace(newEmail) && string.IsNullOrWhiteSpace(newPhone))
            { UI.Toast("No changes made.", ToastType.Info); return; }

            // Live duplicate check during student self-update too
            if (!string.IsNullOrWhiteSpace(newEmail))
            {
                try { Validator.ValidateEmail(newEmail); }
                catch (SRPMSException ex) { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); return; }
                if (_service.IsEmailTaken(newEmail, su.StudentRef.StudentId))
                { UI.Toast("Email already in use by another account.", ToastType.Error); UI.PressAnyKey(); return; }
            }
            if (!string.IsNullOrWhiteSpace(newPhone))
            {
                try { Validator.ValidatePhone(newPhone); }
                catch (SRPMSException ex) { UI.Toast(ex.Message, ToastType.Error); UI.PressAnyKey(); return; }
                if (_service.IsPhoneTaken(newPhone, su.StudentRef.StudentId))
                { UI.Toast("Phone number already in use by another account.", ToastType.Error); UI.PressAnyKey(); return; }
            }

            su.UpdateContactInfo(newEmail, newPhone);
            UI.PressAnyKey();
        }

        static void StudentChangePassword(StudentUser su)
        {
            UI.Banner("CHANGE MY PASSWORD");
            UI.PrintPasswordRules();

            string oldPass = UI.Prompt("Current Password", "hidden", isPassword: true);
            string newPass = UI.Prompt("New Password",     "hidden", isPassword: true);
            string confirm = UI.Prompt("Confirm Password", "hidden", isPassword: true);

            if (newPass != confirm)
            { UI.Toast("Passwords do not match.", ToastType.Error); UI.PressAnyKey(); return; }

            su.ChangePassword(oldPass, newPass);
            UI.PressAnyKey();
        }

        // ══════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════
        static string PromptWithRetry(string label, string hint, Func<string, string> validate)
        {
            while (true)
            {
                string val = UI.Prompt(label, hint);
                if (val.ToLower() == "back") return "back";
                if (string.IsNullOrWhiteSpace(val))
                { UI.Toast($"{label} cannot be empty.", ToastType.Error); continue; }
                try { validate(val); return val; }
                catch (SRPMSException ex) { UI.Toast(ex.Message, ToastType.Error); }
            }
        }

        static string PromptPasswordWithRetry()
        {
            while (true)
            {
                string pass    = UI.Prompt("Password",         "hidden", isPassword: true);
                string confirm = UI.Prompt("Confirm Password", "hidden", isPassword: true);
                if (pass != confirm) { UI.Toast("Passwords do not match.", ToastType.Error); continue; }
                try { Validator.ValidatePassword(pass); return pass; }
                catch (SRPMSException ex) { UI.Toast(ex.Message, ToastType.Error); }
            }
        }
    }
}
