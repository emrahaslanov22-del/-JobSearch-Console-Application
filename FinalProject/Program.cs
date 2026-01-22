using FinalProject;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FinalProject
{
    #region Komekci yoxlamalari ozunda saxlayan class strukturasi
    internal static class ProgramHelper
    {
        public static void WriteSuccess(string message)
        {

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void ClearAndPause(int ms = 1000)
        {
            Thread.Sleep(ms);
            Console.Clear();
        }
        public static string GetValidString(string value)
        {
            while (true)
            {
                Console.Write(value);
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input) && input.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                {
                    return input;
                }
                WriteError("Bu bolme bos olmamalidir ve heriflerden ibaret olmaldir");
            }
        }

        public static int GetValidInt(string message, int min, int max)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine()?.Trim();

                input = input?.Replace(",", "").Replace(".", "");

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                WriteError($"Duzgun reqem daxil edin ({min}-{max}) araliginda");
            }
        }
        public static string GetValidSchool(string message, int minLength)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    WriteError("Bu bolme bos saxlanilmamalidir");
                    continue;
                }

                if (input.Length < minLength)
                {
                    WriteError($"Daxil edilen melumat {minLength} uzunluqundan azdir");
                    continue;
                }

                if (!input.All(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)))
                {
                    WriteError("Yalniz herf ve reqem istifade oluna biler");
                    continue;
                }

                return input;
            }
        }


        public static double GetValidDouble(string value, double min, double max)
        {
            while (true)
            {
                Console.Write(value);
                string? input = Console.ReadLine();

                if (double.TryParse(input, out double result) && result >= min && result <= max)
                {
                    return result;
                }

                WriteError($" {min} ve {max} araliginda duzgun reqem daxil edin");
            }
        }
        public static decimal GetValidDecimal(string value, decimal min)
        {
            while (true)
            {
                Console.Write(value);
                string? input = Console.ReadLine()?.Trim();

                if (input != null)
                {
                    input = input.Replace(',', '.');

                    if (decimal.TryParse(input, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal result) && result >= min)
                    {
                        return result;
                    }
                }

                WriteError($"Minimum {min} mebleginde duzgun reqem daxil edin");
            }
        }

        public static List<string> GetValidList(string message, int minCount = 1)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    WriteError("Bu sahe bos qalmamalidir");
                    continue;
                }

                var list = input
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

                if (list.Count < minCount)
                {
                    WriteError($"Minimum {minCount} bacariq daxil edin");
                    continue;
                }

                if (list.Any(item => !item.All(c => char.IsLetter(c) || char.IsWhiteSpace(c))))
                {
                    WriteError("Bu bolme yalniz herflerden ibaret olmalidir");
                    continue;
                }

                return list;
            }
        }

        public static bool GetYesNo(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine()?.ToLower().Trim();
                if (input == "b") return true;
                if (input == "x") return false;

                WriteError("Secim yanlisdir duzgun secim numune (varsa -> b yoxdursa -> x): ");
            }
        }

        public static string GetValidGit(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    WriteError("GitHub bos ola bilmez");
                    continue;
                }

                if (!Regex.IsMatch(input, @"^[a-zA-Z0-9\-_/\.]+$"))
                {
                    WriteError("GitHub format sehvdir numune(amrah23)");
                    continue;
                }

                return input;
            }
        }

        public static string GetValidLinkedIn(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    WriteError("LinkedIn bos ola bilmez");
                    continue;
                }

                if (!Regex.IsMatch(input, @"^[a-zA-Z0-9\-_/\.]+$"))
                {
                    WriteError("LinkedIn format sehvdir numune: amrah23");
                    continue;
                }

                return input;
            }
        }
        public static string GetValidPhone(string value)
        {
            while (true)
            {
                Console.Write(value);
                string? input = Console.ReadLine()?.Trim();

                if (input != null && Regex.IsMatch(input, @"^(050|051|055|070|077|099)\d{7}$"))
                {
                    return input;
                }
                WriteError("Telefon formati sehvdir Numune: 0501234567");
            }
        }

        public static DateTime GetValidDate(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (DateTime.TryParse(input, out DateTime result))
                {
                    if (result > DateTime.Now)
                    {
                        WriteError("Daxil etdiyiniz tarixden emin olun Yasanmamis tarix qeyd etmeyin");
                        continue;
                    }
                    return result;
                }

                WriteError("Yanlis tarix formati: 2022-01-21");
            }
        }
        public static string GetSimpleInput(string value)
        {
            while (true)
            {
                Console.Write(value);
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }
                WriteError("Bu bolme bos olmamamalidir");
            }
        }

        public static List<Language> GetValidLanguages(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Dil bilileri bos olmamalidir Numne (English B1, Azerbajan C2)");
                    continue;
                }

                var languages = new List<Language>();

                var items = input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                bool allValid = true;
                foreach (var item in items)
                {
                    var parts = item.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    if (parts.Length >= 2)
                    {
                        languages.Add(new Language
                        {
                            Name = parts[0],
                            Level = parts[1]
                        });
                    }
                    else
                    {
                        WriteError($"Daxil etme yanlisdir");
                        allValid = false;
                        break;
                    }
                }

                if (allValid && languages.Count > 0)
                    return languages;
            }
        }
        public static string GetUserSeparatedString(string message)
        {
            Console.Write(message);
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var result = new string(input.Select(c => char.IsDigit(c) || char.IsLetter(c) || char.IsWhiteSpace(c) ? c : ',').ToArray());

            while (result.Contains(",,"))
                result = result.Replace(",,", ",");

            result = result.Trim(',');

            return result;
        }
    }
    #endregion

    #region Data (Bunovre) classlar strukturasi
    internal abstract class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
        public abstract void ShowInfo();
    }
    internal class Worker : User
    {
        public int Age { get; set; }
        public List<Cv> Cvs { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
        public List<AppliedVacancy> AppliedVacancies { get; set; } = new();
        public override void ShowInfo()
        {
            Console.WriteLine($@"
Ad:{Name} 
Soyad: {Surname} 
Yas: {Age}
Cv:{string.Join(",",Cvs)}
Seher: {City}
Elaqe nomresi: {Phone}");
        }
    }

    internal class Employer : User
    {
        public int Age { get; set; }
        public string? CompanyName { get; set; }
        public List<Vacancy> Vacancies { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
        public override void ShowInfo()
        {
            Console.WriteLine($@"
     Ad: {Name} 
     Soyad: {Surname} 
     Yas: {Age} 
     Sirket: {CompanyName} 
     Seher: {City} 
     Elaqe nomresi: {Phone}");
        }
    }

    internal class Cv
    {
        public string? Specialty { get; set; }
        public string? School { get; set; }
        public double UniScore { get; set; }
        public List<string> Skills { get; set; } = new();
        public List<string> Companies { get; set; } = new();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<Language> Languages { get; set; } = new();
        public bool HasHonorsDiploma { get; set; }
        public string? GitLink { get; set; }
        public string? LinkedIn { get; set; }
        public override string ToString()
        {
            return $@"
                    Ixtisas: {Specialty}
                    Mektab:  {School}
                    Unverstete qebul bali: {UniScore}
                    Bacariqlar: {string.Join(", ", Skills)}
                    Is teceurbesi: {string.Join(", ", Companies)}
                    Ise qebul tarixi: {StartDate}
                    Isden cixma tarixi: {EndDate}
                    Dil bilikleri: {string.Join(", ", Languages)}
                    Ferqlenme diplomu: {(HasHonorsDiploma ? "Var" : "Yox")}
                    GitHub: {GitLink}
                    LinkedIn: {LinkedIn}";
        }
    }

    internal class Language
    {
        public string? Name { get; set; } = string.Empty;
        public string? Level { get; set; } = string.Empty;
        public override string ToString()
        {
            return $"{Name} {Level}";
        }
    }

    internal class Vacancy
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public decimal Salary { get; set; }
        public int MinExperienceYears { get; set; }
        public DateTime PostDate { get; set; } = DateTime.Now;
        public List<Guid> Appliers { get; set; } = new();

        public override string ToString()
        {
            return $@"
    Basliq: {Title}
    Tesvir: {Description}
    Kateqoriya: {Category}
    Emek haqqi: {Salary}
    Tecrube: {MinExperienceYears} il
    Tarix: {PostDate}";
        }
    }

    internal enum AppStatus
    {
        Baxilir,
        Tesdiqlendi,
        Imtina
    }
    internal class AppliedVacancy
    {
        public Guid VacancyId { get; set; }
        public AppStatus Status { get; set; } = AppStatus.Baxilir;
    }
    internal class Notification
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Message { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public Guid FromUserId { get; set; }
        public Guid RelatedVacancyId { get; set; }
        public AppStatus Status { get; set; } = AppStatus.Baxilir;
        public bool IsRead { get; set; } = false;
    }
    #endregion

    #region Save and Read file Strukturasi
    internal static class Logger
    {
        private const string LogFile = "AppHistory.log";
        public static void Write(string message, string level = "INFO")
        {
            try
            {
                string log = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}";
                File.AppendAllText(LogFile, log);
            }
            catch { }
        }
    }

    internal static class WorkerJson
    {
        private const string Path = "workers.json";
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        public static List<Worker> Read()
        {
            try
            {
                if (!File.Exists(Path)) return new List<Worker>();

                string json = File.ReadAllText(Path);
                if (string.IsNullOrWhiteSpace(json)) return new List<Worker>();

                var list = JsonSerializer.Deserialize<List<Worker>>(json);
                Logger.Write($"Isci kolleksiyasi oxundu: {list?.Count ?? 0}");
                return list ?? new List<Worker>();
            }
            catch (Exception ex)
            {
                Logger.Write($"Melumat oxunmadi {ex.Message}");
                return new List<Worker>();
            }
        }

        public static void Write(List<Worker> workers)
        {
            try
            {
                string json = JsonSerializer.Serialize(workers, Options);
                File.WriteAllText(Path, json);
                Logger.Write("Isci kolleksiyasi yenilendi.");
            }
            catch (Exception ex)
            {
                Logger.Write($"isci melumati yazilmadi. {ex.Message}");
            }
        }
    }

    internal static class EmployerJson
    {
        private const string Path = "employers.json";

        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static List<Employer> Read()
        {
            try
            {
                if (!File.Exists(Path))
                {
                    Logger.Write("file tapilmadi yenisi yaradilir..");
                    return new List<Employer>();
                }

                string json = File.ReadAllText(Path);

                if (string.IsNullOrWhiteSpace(json)) return new List<Employer>();

                var employers = JsonSerializer.Deserialize<List<Employer>>(json);

                Logger.Write($"Sahibkar kolleksiyasi log olundu {employers?.Count ?? 0}");
                return employers ?? new List<Employer>();
            }
            catch (Exception ex)
            {
                Logger.Write($"Loglama alinamdi {ex.Message}");
                return new List<Employer>();
            }
        }
        public static void Write(List<Employer> employers)
        {
            try
            {
                string json = JsonSerializer.Serialize(employers, _options);
                File.WriteAllText(Path, json);

                Logger.Write("Sahibkar kolleksiyasi file yazildi");
            }
            catch (Exception ex)
            {
                Logger.Write($"Loglama bas vermedi: {ex.Message}");
            }
        }
    }
    #endregion

    #region ozunde funksionalliqlar saxlayan classlar sturkturasi
    internal class WorkerMenu
    {
        private Worker worker;

        public WorkerMenu(Worker worker)
        {
            this.worker = worker;
        }

        public void Show()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine($@"  Xos gelmisiniz {worker.Name} 
                                    
            1 -> Vakansiyalar 
            2 -> Cv elave et/ redakt et 
            3 -> Muraciet tarixcesi 
            4 -> Bildirisler 
            0 -> Cixis et");

                Console.Write("Secim edin: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ProgramHelper.ClearAndPause();
                        BrowseVacancies();
                        break;
                    case "2":
                        ProgramHelper.ClearAndPause();
                        ManageCv();
                        break;
                    case "3":
                        ProgramHelper.ClearAndPause();
                        JobHistory();
                        break;
                    case "4":
                        ProgramHelper.ClearAndPause();
                        NotificationCenter();
                        break;

                    case "0":
                        exit = true;
                        break;
                    default:
                        ProgramHelper.WriteError("Secim yanlisdir");
                        ProgramHelper.ClearAndPause();
                        break;
                }
            }
        }
        private void BrowseVacancies()
        {
            var employers = EmployerJson.Read();
            var allVacancies = employers
                .SelectMany(e => e.Vacancies, (e, v) => new { Employer = e, Vacancy = v })
                .ToList();

            if (!allVacancies.Any())
            {
                ProgramHelper.WriteError("Vakansiya tapilmadi");
                ProgramHelper.ClearAndPause();
                return;
            }

            Console.WriteLine("\t\tMovcud vakansiyalar");
            for (int i = 0; i < allVacancies.Count; i++)
            {
                var v = allVacancies[i].Vacancy;
                Console.WriteLine($@"{i + 1}. 
             Basliq: {v.Title} 
             Sirket: {allVacancies[i].Employer.CompanyName} 
             Tecurbe: {v.MinExperienceYears} il  
             Emek haqqi: {v.Salary}
             Kateqoriya: {v.Category}
             Tesvir: {v.Description} ");
            }

            Console.Write("\nMuraciet etmek istediyiniz vakansiya: ");
            if (!int.TryParse(Console.ReadLine(), out int sel) || sel == 0)
                return;

            if (sel < 1 || sel > allVacancies.Count)
            {
                ProgramHelper.WriteError("Secim yanlisdir");
                ProgramHelper.ClearAndPause();
                return;
            }

            var selectedVacancy = allVacancies[sel - 1].Vacancy;
            var employer = allVacancies[sel - 1].Employer;

            if (!worker.Cvs.Any())
            {
                ProgramHelper.WriteError("CV-niz yoxdur, once Cv elave edin");
                ProgramHelper.ClearAndPause();
                return;
            }

            if (worker.AppliedVacancies.Any(a => a.VacancyId == selectedVacancy.Id))
            {
                ProgramHelper.WriteError("Secdiyiniz vakansiyaya muraciet etmisiz");
                ProgramHelper.ClearAndPause();
                return;
            }

            worker.AppliedVacancies.Add(new AppliedVacancy { VacancyId = selectedVacancy.Id });

            employer.Notifications.Add(new Notification
            {
                Message = $"{worker.Name} {worker.Surname} vakansiyaniza muraciet etmisdir: {selectedVacancy.Title}",
                FromUserId = worker.Id,
                RelatedVacancyId = selectedVacancy.Id,
                Status = AppStatus.Baxilir,
                Date = DateTime.Now
            });

            var workersDb = WorkerJson.Read();
            var workerDb = workersDb.
                First(w => w.Id == worker.Id);
            workerDb.AppliedVacancies = worker.AppliedVacancies;
            WorkerJson.Write(workersDb);

            var employersDb = EmployerJson.Read();
            var employerDb = employersDb.
                First(e => e.Id == employer.Id);
            employerDb.Notifications = employer.Notifications;
            EmployerJson.Write(employersDb);

            ProgramHelper.ClearAndPause();
            ProgramHelper.WriteSuccess("Muraciet uqurla gonderlidi");
            return;
        }

        private void ManageCv()
        {
            bool isBack = false;
            while (!isBack)
            {
                if (!worker.Cvs.Any())
                {
                    ProgramHelper.WriteError("CV-niz tapilmadi. Yeni CV yaradin");
                    CvService.CreateCv(worker);
                    return;
                }

                ProgramHelper.ClearAndPause();
                Console.WriteLine("Movcud Cv-im");

                for (int i = 0; i < worker.Cvs.Count; i++)
                {
                    Console.WriteLine(worker.Cvs[i]);
                    Console.WriteLine();
                }

                Console.WriteLine("\n1.Duzelis et");
                Console.WriteLine("2. Esas menyu");
                Console.Write("Secim edin: ");
                string? sel = Console.ReadLine();

                switch (sel)
                {
                    case "1":
                        CvService.EditCv(worker.Cvs[0]);
                        var workersDb = WorkerJson.Read();
                        var workerDb = workersDb.
                            First(w => w.Id == worker.Id);
                        workerDb.Cvs = worker.Cvs;
                        WorkerJson.Write(workersDb);
                        break;

                    case "2":
                        isBack = true;
                        break;

                    default:
                        ProgramHelper.ClearAndPause();
                        ProgramHelper.WriteError("Secim duzugun daxil edilmeyib");
                        break;
                }
                ;
            }
        }
        private void JobHistory()
        {
            var employers = EmployerJson.Read();
            while (true)
            {
                var applied = worker.AppliedVacancies
                    .Select(a => new
                    {
                        Vacancy = employers
                            .SelectMany(e => e.Vacancies)
                            .FirstOrDefault(v => v.Id == a.VacancyId),
                        Status = a.Status
                    })
                    .Where(a => a.Vacancy != null)
                    .ToList();

                if (!applied.Any())
                {
                    ProgramHelper.WriteError("Muraciet tarixcesi bosdur");
                    ProgramHelper.ClearAndPause();
                    return;
                }

                Console.WriteLine("Muraciet etdiyin vakansiyalar tarixcesi");

                var statusMap = new Dictionary<AppStatus, string>
        {
            { AppStatus.Baxilir, "Baxilir..." },
            { AppStatus.Tesdiqlendi, "Tesdiqlendi..." },
            { AppStatus.Imtina, "Imtina edildi..." }
        };

                for (int i = 0; i < applied.Count; i++)
                {
                    var v = applied[i].Vacancy!;
                    string statusText = statusMap.ContainsKey(applied[i].Status) ? statusMap[applied[i].Status] : "Namelum";
                    var company = employers.FirstOrDefault(e => e.Vacancies.Contains(v))?.CompanyName;

                    Console.WriteLine($@"
{i + 1}.
    Tesvir: {v.Title} 
    Sirket: {company}
    Status: {statusText}");
                }

                Console.Write("\nSecim edin (0 - Geri qayit): ");
                string? input = Console.ReadLine()?.Trim();
                if (input == "0") return;

                if (!int.TryParse(input, out int sel) || sel < 1 || sel > applied.Count)
                {
                    ProgramHelper.ClearAndPause();
                    ProgramHelper.WriteError("Secim yanlisdir");
                    continue;
                }
            }
        }

        private void NotificationCenter()
        {
            if (!worker.Notifications.Any())
            {
                ProgramHelper.WriteError("Bildiris yoxdur.");
                ProgramHelper.ClearAndPause();
                return;
            }

            var sortedNotifs = worker.Notifications.
                OrderByDescending(n => n.Date).ToList();

            Console.WriteLine("\t\tBildirsler");
            for (int i = 0; i < sortedNotifs.Count; i++)
            {
                var statusMap = new Dictionary<AppStatus, string>
                {
                    { AppStatus.Baxilir, "Baxilir..." },
                    { AppStatus.Tesdiqlendi, "Tesdiq edildi..." },
                    { AppStatus.Imtina, "Imtina edildi..." }
                };

                string statusText = statusMap.
                    ContainsKey(sortedNotifs[i].Status)
                    ? statusMap[sortedNotifs[i].Status]
                    : "Namelum";

                Console.WriteLine($@"
    {i + 1}.
    Status: {statusText} 
    Mesaj: {sortedNotifs[i].Message} 
    Tarix: {sortedNotifs[i].Date}");
            }

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n1 -> Esas menyuya qayit");
                string? choice = Console.ReadLine();
                if (choice == "1")
                    exit = true;
                else
                    ProgramHelper.ClearAndPause();
                    ProgramHelper.WriteError("Secim yanlis daxil edilib");
            }
        }
    }

    internal static class CvService
    {
        public static Cv CreateCv(Worker worker)
        {
            var cv = new Cv();

            cv.Specialty = ProgramHelper.GetValidString("Ixtisas: ");

            cv.School = ProgramHelper.GetValidSchool("Meketeb numune(1 sayli orta mekteb): ", 3);

            double score = ProgramHelper.GetValidDouble("Universtet bali numune(min 10 max 100): ", 10, 100);

            cv.HasHonorsDiploma = ProgramHelper.GetYesNo("Ferqlenme diplomunuz var? (b/x): ");

            cv.Companies = ProgramHelper.GetValidList("is tecurbesi numune(Akkord MMC, NB GROUP ASC): ", 1);

            cv.Skills = ProgramHelper.GetValidList("Bacarıqlar nemune: (Ozune inam, Problem hell etme): ", 1);

            cv.StartDate = ProgramHelper.GetValidDate("Ise baslama tarixi numune(2022-02-22): ");

            while (true)
            {
                cv.EndDate = ProgramHelper.GetValidDate("Isden cixma tarixi numune(2023-03-23): ");

                if (cv.EndDate >= cv.StartDate)
                {
                    break;
                }

                ProgramHelper.WriteError("Isden cixma tarixi ise girme tarixinden evvel olmamaldir");
            }

            cv.Languages = ProgramHelper.GetValidLanguages("Haansi dilleri bilirsiz? numune(English B1, Azerbaijan C2): ");

            cv.GitLink = ProgramHelper.GetValidGit("Git link: ");

            cv.LinkedIn = ProgramHelper.GetValidLinkedIn("LinkedIn: ");

            worker.Cvs.Add(cv);
            var workers = WorkerJson.Read();
            var w = workers.FirstOrDefault(x => x.Id == worker.Id);
            if (w != null)
            {
                w.Cvs = worker.Cvs;
                WorkerJson.Write(workers);
            }
            return cv;
        }

        public static void EditCv(Cv cv)
        {
            bool isDon = false;
            while (!isDon)
            {
                ProgramHelper.ClearAndPause();
                Console.WriteLine("Cv-niz de duzelis etmek istediyiniz katekoriyalardan birini secin");
                Console.WriteLine($@" Katekoriya:
         1 -> ixtisas
         2 -> tehsil
         3 -> univrstet bali
         4 -> bacariqlar
         5 -> is tecurbesi
         6 -> baslama / bitme
         7 -> dil biliyi
         8 -> git / linkedin ");
                Console.Write("Secim edin: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        cv.Specialty = ProgramHelper.GetValidString("Yeni ixtisas: ");
                        isDon = true;
                        break;
                    case "2":
                        cv.School = ProgramHelper.GetValidSchool("Yeni tehsil: ", 0);
                        isDon = true;
                        break;
                    case "3":
                        cv.UniScore = ProgramHelper.GetValidDouble("Yeni universtet bali (min-10 | max-100): ", 10, 100);
                        isDon = true;
                        break;
                    case "4":
                        cv.Skills = ProgramHelper.GetValidList("Bacarıqlar numune: (Ozune inam, Problem hell etme): ", 1);
                        isDon = true;
                        break;
                    case "5":
                        cv.Companies = ProgramHelper.GetValidList("is tecurbesi numune(Akkord MMC, NB GROUP ASC): ", 1);
                        isDon = true;
                        break;
                    case "6":
                        cv.StartDate = ProgramHelper.GetValidDate("Ise baslama tarixi numune(2022-02-22): ");
                        isDon = true;
                        while (true)
                        {
                            cv.EndDate = ProgramHelper.GetValidDate("Isden cixma tarixi numune(2023-03-23): ");

                            if (cv.EndDate >= cv.StartDate)
                            {
                                break;
                            }

                            ProgramHelper.WriteError("Isden cixma tarixi ise girme tarixinden evvel olmamaldir");
                        }
                        break;
                    case "7":
                        cv.Languages = ProgramHelper.GetValidLanguages("Haansi dilleri bilirsiz? numune(English B1, Azerbaijan C2): ");
                        isDon = true;
                        break;
                    case "8":
                        cv.GitLink = ProgramHelper.GetValidGit("Yeni Git: ");
                        cv.LinkedIn = ProgramHelper.GetValidLinkedIn("Yeni Linkedin: ");
                        isDon = true;
                        break;
                    default:
                        ProgramHelper.ClearAndPause();
                        ProgramHelper.WriteError("Secim dzugun daxil edilmeyib");
                        break;
                }
            }
            ProgramHelper.ClearAndPause();
            ProgramHelper.WriteSuccess("CV redakt edildi");
        }
    }

    internal class EmployerMenu
    {
        private Employer employer;
        public EmployerMenu(Employer employer)
        {
            this.employer = employer;
        }
        public void Show()
        {
            bool exit = false;

            while (!exit)
            {
                ProgramHelper.ClearAndPause();
                Console.WriteLine($@"Xos gelmisiz, {employer.CompanyName} Temsilcisi: {employer.Name}
            
            1 -> Vakansiyalar
            2 -> Bildirisler
            3 -> Profil Melumatlari
            0 -> Cixis et");
                Console.Write("Secim edin: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ProgramHelper.ClearAndPause();
                        ManageVacancies();
                        break;
                    case "2":
                        ProgramHelper.ClearAndPause();
                        NotificationsCenter();
                        break;
                    case "3":
                        ProgramHelper.ClearAndPause();
                        ShowProfile();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        ProgramHelper.ClearAndPause();
                        ProgramHelper.WriteError("Secim yanlsidir");
                        break;
                }
            }
        }
        private void ManageVacancies()
        {
            bool back = false;

            while (!back)
            {
                ProgramHelper.ClearAndPause();
                Console.WriteLine("Movcud Vakansiyalariniz");

                if (!employer.Vacancies.Any())
                    ProgramHelper.WriteError("Vakansiya yoxdur");

                else
                {
                    for (int i = 0; i < employer.Vacancies.Count; i++)
                        Console.WriteLine($@"
{i + 1}. 
                {employer.Vacancies[i]}");
                }

                Console.WriteLine(@"
             
             A -> Yeni vakansiya yarat
             B -> Geri qayit");

                Console.Write("Secim edin: ");
                string? sel = Console.ReadLine()?.ToUpper();

                switch (sel)
                {
                    case "A":
                        ProgramHelper.ClearAndPause();
                        CreateVacancy();
                        break;
                    case "B":
                        back = true;
                        break;
                    default:
                        ProgramHelper.ClearAndPause();
                        ProgramHelper.WriteError("Secim yanlisdir");
                        break;
                }
            }
        }
        private void CreateVacancy()
        {
            var vacancy = new Vacancy();

            vacancy.Title = ProgramHelper.GetValidString("Basliq: ");

            vacancy.Description = ProgramHelper.GetUserSeparatedString("Tesvir: ");

            vacancy.Category = ProgramHelper.GetValidString("Katekoriya: ");

            vacancy.Salary = ProgramHelper.GetValidDecimal("Emek haqqi numune(baslanqic 0 Manat): ", 0M);

            vacancy.MinExperienceYears = ProgramHelper.GetValidInt("Tecurbe ili numune(min 0 il | max 10 il): ", 0, 10);

            int tecurbe = ProgramHelper.GetValidInt("Tecurbe ili numune(min 0 il | max 10 il): ", 0, 10);

            vacancy.PostDate = DateTime.Now;

            employer.Vacancies.Add(vacancy);

            var employers = EmployerJson.Read();
            var dbEmployer = employers.
                First(e => e.Id == employer.Id);
            dbEmployer.Vacancies = employer.Vacancies;

            EmployerJson.Write(employers);

            ProgramHelper.WriteSuccess("Vakansiya uqurla yaradildi");
            ProgramHelper.ClearAndPause();
        }

        private void NotificationsCenter()
        {
            if (!employer.Notifications.Any())
            {
                ProgramHelper.WriteError("Bildiris yoxdur");
                ProgramHelper.ClearAndPause();
                return;
            }

            bool exit = false;
            while (!exit)
            {
                ProgramHelper.ClearAndPause();
                var notifications = employer.Notifications
                    .OrderByDescending(n => n.Date)
                    .ToList();

                Console.WriteLine("Vakansiyaya muracietler");

                for (int i = 0; i < notifications.Count; i++)
                {
                    var n = notifications[i];
                    Console.WriteLine($@"
{i + 1}. 
    Status: {n.Status} 
    Mesaj: {n.Message}");
                }

                Console.Write("\nSecim edin (0 - geri): ");
                if (!int.TryParse(Console.ReadLine(), out int sel))
                {
                    ProgramHelper.ClearAndPause();
                    ProgramHelper.WriteError("Secim yanlisdir");
                    continue;
                }

                if (sel == 0)
                {
                    exit = true;
                    continue;
                }

                if (sel < 1 || sel > notifications.Count)
                {
                    ProgramHelper.ClearAndPause();
                    ProgramHelper.WriteError("Secim yanlisdir");
                    continue;
                }

                var notif = notifications[sel - 1];

                if (notif.Status != AppStatus.Baxilir)
                {
                    ProgramHelper.ClearAndPause();
                    ProgramHelper.WriteError("Bu muraciet cavablandirilib");
                    ProgramHelper.ClearAndPause();
                    continue;
                }

                HandleDecision(notif);
            }
        }
        private void HandleDecision(Notification notif)
        {
            var workers = WorkerJson.Read();
            var employers = EmployerJson.Read();

            var worker = workers.FirstOrDefault(w => w.Id == notif.FromUserId);
            if (worker == null) return;

            bool decisionMade = false;

            while (!decisionMade)
            {
                ProgramHelper.ClearAndPause();
                Console.WriteLine("Muraciet edenin melumatlari");
                worker.ShowInfo();

                var cv = worker.Cvs.FirstOrDefault();
                if (cv != null)
                {
                 
                }
                Console.Write("\nQerar (t - tesdiq / i - imtina / 0 - geri): ");
                string? choice = Console.ReadLine()?.ToLower();

                if (choice == "0")
                    return;

                if (choice != "t" && choice != "i")
                {
                    ProgramHelper.WriteError("Secim yanlisdir, yeniden cehd edin");
                    ProgramHelper.ClearAndPause();
                    continue;
                }

                bool accepted = choice == "t";
                notif.Status = accepted ? AppStatus.Tesdiqlendi : AppStatus.Imtina;

                var applied = worker.AppliedVacancies
                    .FirstOrDefault(a => a.VacancyId == notif.RelatedVacancyId);

                if (applied != null)
                    applied.Status = notif.Status;

                worker.Notifications.Add(new Notification
                {
                    Message = $"{employer.CompanyName} muracietinizi {(accepted ? "tesdiqledi" : "imtina eledi")}.",
                    FromUserId = employer.Id,
                    RelatedVacancyId = notif.RelatedVacancyId,
                    Status = notif.Status,
                    Date = DateTime.Now
                });

                var dbEmployer = employers.First(e => e.Id == employer.Id);
                dbEmployer.Notifications = employer.Notifications;

                EmployerJson.Write(employers);
                WorkerJson.Write(workers);

                ProgramHelper.ClearAndPause();
                ProgramHelper.WriteSuccess("Qerar qeyde alindi.");
                decisionMade = true;
            }
        }
        private void ShowProfile()
        {
            ProgramHelper.ClearAndPause();
            Console.WriteLine($@"Ad: {employer.Name}
         Soyad: {employer.Surname}
         Sirket: {employer.CompanyName}
         Seher: {employer.City}
         Telefon: {employer.Phone}
         Yas: {employer.Age}");
        }
    }
    internal class Start
    {
        public void Show()
        {
            bool exit = false;

            while (!exit)
            {
                ProgramHelper.ClearAndPause();
                Console.Title = "Boss.az";
                Console.ForegroundColor = ConsoleColor.Black;
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("                                   WWW.BOSS.AZ                            ");
                Console.WriteLine();
                Console.WriteLine(" BOSSAZ Company MMC ile:                                                  ");
                Console.WriteLine("          ~Is axtatrisini asnlasdirin                                     ");
                Console.WriteLine("          ~Uyuqun isleri kesf edin                                        ");
                Console.WriteLine("          ~Hesabiniza daxil olun ve en yeni vakansiyalari gormeye baslayin");
                Console.WriteLine("          ~Gundelik 100+ yeni vakansiyalar                                ");
                Console.ResetColor();

                Console.WriteLine($@"
        1 -> Giris et
        2 -> Qeydiyyatdan kec
        0 -> Cixis et");

                Console.Write("Secim edin: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ProgramHelper.ClearAndPause();
                        AccountLogin();
                        break;
                    case "2":
                        ProgramHelper.ClearAndPause();
                        UserRegistration();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        ProgramHelper.ClearAndPause();
                        ProgramHelper.WriteError("Secim yanlisdir..");
                        break;
                }
            }
        }
        private void AccountLogin()
        {
            ProgramHelper.ClearAndPause();
            Console.WriteLine(@"
    Daxil olma qaydasi Numune:
    Username: Emrah123 -> press Enter
    Passwor: Emrah123  -> press Enet");
            Console.WriteLine();
            Console.Write("Username: ");
            string? username = Console.ReadLine()?.Trim().ToLower();
            Console.Write("Password: ");
            string? password = Console.ReadLine().Trim()?.ToLower();

            var workers = WorkerJson.Read();
            var worker = workers.
                FirstOrDefault(w => w.Username == username && w.Password == password);
            if (worker != null)
            {
                new WorkerMenu(worker).Show();
                return;
            }

            var employers = EmployerJson.Read();
            var employer = employers.
                FirstOrDefault(e => e.Username == username && e.Password == password);
            if (employer != null)
            {
                new EmployerMenu(employer).Show();
                return;
            }

            ProgramHelper.WriteError("Username ve ya password yanlsidir");
            ProgramHelper.ClearAndPause();
            return;
        }

        private bool IsUsernameExist(string username)
        {
            var workers = WorkerJson.Read();
            var employers = EmployerJson.Read();

            bool existsInWorkers = workers.Any(w => w.Username?.ToLower() == username.ToLower());
            bool existsInEmployers = employers.Any(e => e.Username?.ToLower() == username.ToLower());

            return existsInWorkers || existsInEmployers;
        }

        private void UserRegistration()
        {
            bool back = false;

            while (!back)
            {
                ProgramHelper.ClearAndPause();
                Console.WriteLine(@"
    Qeydiyyat novu
        1 -> Is axtariram
        2 -> Vakansiya elan edirem
        0 -> Geri");

                Console.Write("Secim edin: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ProgramHelper.ClearAndPause();
                        RegisterWorker();
                        back = true;
                        break;

                    case "2":
                        ProgramHelper.ClearAndPause();
                        RegisterEmployer();
                        back = true;
                        break;

                    case "0":
                        back = true;
                        break;

                    default:
                        ProgramHelper.ClearAndPause();
                        ProgramHelper.WriteError("Secim yanlisdir, yeniden cehd edin");
                        break;
                }
            }
        }
        private void RegisterWorker()
        {
            var worker = new Worker();
            CollectUserInfo(worker);

            var workers = WorkerJson.Read();
            workers.Add(worker);
            WorkerJson.Write(workers);

            ProgramHelper.WriteSuccess("Qeydiyyat uqurla tamamlandi");
            ProgramHelper.ClearAndPause();
            new WorkerMenu(worker).Show();
        }
        private void RegisterEmployer()
        {
            var employer = new Employer();
            CollectUserInfo(employer);

            employer.CompanyName = ProgramHelper.GetValidString("Sirketin adi numune(Akkord MMC): ");

            var employers = EmployerJson.Read();
            employers.Add(employer);
            EmployerJson.Write(employers);

            ProgramHelper.WriteSuccess("Qeyydiyat uqurla tamamlandi");
            ProgramHelper.ClearAndPause();

            new EmployerMenu(employer).Show();
        }

        private void CollectUserInfo(User user)
        {
            while (true)
            {
                Console.Write("Username: ");
                string? inputUsername = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrWhiteSpace(inputUsername))
                {
                    ProgramHelper.WriteError("Username bos ola bilmez");
                    continue;
                }

                if (IsUsernameExist(inputUsername))
                {
                    ProgramHelper.WriteError("Bu istfadeci adi ile qeydiyyatdan kecilmisdir yeniden cehd edin");
                }
                else
                {
                    user.Username = inputUsername;
                    break;
                }
            }

            user.Password = ProgramHelper.GetSimpleInput("Password: ")?.Trim().ToLower();

            user.Name = ProgramHelper.GetValidString("Ad: ");

            user.Surname = ProgramHelper.GetValidString("Soyad: ");

            user.City = ProgramHelper.GetValidString("Seher: ");

            user.Phone = ProgramHelper.GetValidPhone("Telefon: ");

            int age = ProgramHelper.GetValidInt("Yas Numune(18-65) araliqi: ", 18, 65);

            if (user is Worker w) w.Age = age;
            else if (user is Employer e) e.Age = age;
        }
    }
    #endregion

    #region Main Start Project
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Start BossAZ = new Start();
                BossAZ.Show();
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
    #endregion
}

