using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Tools;
public static class LogManager
{
    static string LogDirPath = "Log";

    ///  סעיף 6: פונקציה שיוצרת את הקובץ/תיקיות ומחזירה את הנתיב המלא
    private static string CreateLogFile()
    {
        DirectoryInfo logDir = Directory.CreateDirectory(LogDirPath);
        int day = DateTime.Now.Day;
        int month = DateTime.Now.Month;
        int year = DateTime.Now.Year;

        if (!Directory.Exists($@"{logDir.FullName}\{year}"))
        {
            logDir.CreateSubdirectory(year.ToString());
        }

        if (!Directory.Exists($@"{logDir.FullName}\{year}\{month}"))
        {
            logDir.CreateSubdirectory($@"{year}\{month}");
        }

        string filePath = $@"{logDir.FullName}\{year}\{month}\{day}.txt";

        if (!File.Exists(filePath))
        {
            File.Create(filePath).Close();
        }

        return filePath;
    }

    public static void WriteToLog(string message)
    {
        string filePath = CreateLogFile();

        using (StreamWriter writer = new StreamWriter(filePath, true))
        {
            writer.WriteLine(message);
        }
    }
    public static void WriteStart(string projectName, string methodName, string? message = null)
    {
        WriteToLog($"{DateTime.Now}\t{projectName}.{methodName}:\t{message}");
    }
    public static void WriteEnd(string projectName, string methodName, string? message = null)
    {
        WriteToLog($"{DateTime.Now}\t{projectName}.{methodName}:\t{message}");
    }
    public static void CleanLog()
    {
        string rootPath = Path.GetFullPath(LogDirPath);
        if (!Directory.Exists(rootPath)) return;

        DateTime limitDate = DateTime.Now.AddMonths(-2);

        // עוברים על כל תיקיות השנים
        foreach (string yearDir in Directory.GetDirectories(rootPath))
        {
            // עוברים על כל תיקיות החודשים בתוך כל שנה
            foreach (string monthDir in Directory.GetDirectories(yearDir))
            {
                // מנסים להבין מה התאריך של התיקייה לפי שמה
                string yearName = Path.GetFileName(yearDir);
                string monthName = Path.GetFileName(monthDir);

                if (int.TryParse(yearName, out int year) && int.TryParse(monthName, out int month))
                {
                    DateTime folderDate = new DateTime(year, month, 1);

                    // אם התאריך של התיקייה ישן יותר מהגבול (חודשיים אחורה) - מוחקים
                    if (folderDate < new DateTime(limitDate.Year, limitDate.Month, 1))
                    {
                        Directory.Delete(monthDir, true); // true מוחק גם את הקבצים בפנים
                    }
                }
            }

            // אם תיקיית השנה התרוקנה לגמרי, נמחק גם אותה
            if (Directory.GetDirectories(yearDir).Length == 0)
            {
                Directory.Delete(yearDir);
            }
        }

    }
}