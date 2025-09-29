using Processes.Task_1;
using System.Diagnostics;

string baseDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
string childProcessExePath = Path.Combine(baseDir, "ForChildProcessExe", "ChildProcess");
string childCalcExePath = Path.Combine(baseDir, "ForChildCalcExe", "ChildCalc");
string childWordInFileCouter = Path.Combine(baseDir, "ForChildWordInFileCouter", "ChildWordInFileCouter");

childProcessExePath = Path.GetFullPath(childProcessExePath);
bool IsCicleWorking = true;

using ProcessController proc = new(childProcessExePath);
while (IsCicleWorking)
{
    string? option = "";
    Console.WriteLine("Меню");
    Console.WriteLine("1. Выбрать исполняемый файл");
    Console.WriteLine("2. Создать процесс");
    Console.WriteLine("3. Создать процесс и ожидать его завершения");
    Console.WriteLine("4. Закрыть процесс");
    Console.WriteLine("5. Создать процесс и Посчитать 7+3 (Для начала выбрать 2-й Exe)");
    Console.WriteLine("6. Создать процесс и Посчитать сколько раз в файле встречается слово \"bicycle\" (Для начала выбрать 3-й Exe)");
    Console.WriteLine("7. Выход");
    option = Console.ReadLine();


    if (option == null)
    {
        Console.WriteLine("Вы ничего не ввели");
        Console.WriteLine("\n");
    }

    else
    {
        switch (option)
        {
            case "1":
                Console.Clear();
                Console.WriteLine($"Текущий путь {proc.ExePath}");
                Console.WriteLine("1. Обычный exe (1-2 задание)");
                Console.WriteLine("2. Принимающий простое уравнение (3 задание)");
                Console.WriteLine("3. Считающий количество слов в файле (4 задание)");
                Console.WriteLine("4. Ничего не менять");
                switch (Console.ReadLine())
                {
                    case "1":
                        proc.ChangePath(childProcessExePath);
                        break;

                    case "2":
                        proc.ChangePath(childCalcExePath);
                        break;

                    case "3":
                        proc.ChangePath(childWordInFileCouter);
                        break;

                    case "4":
                        break;

                    default:
                        Console.WriteLine("Ввод не распознан, ничего не изменилось");
                        break;
                }
                break;

            case "2":
                proc.Start();
                break;

            case "3":
                proc.StartAndWait();
                proc.PrintExitCode();
                break;

            case "4":
                proc.Kill();
                proc.PrintExitCode();
                break;

            case "5":
                string[] arguments = new string[]
                {
                    "7", "+", "3"
                };
                proc.ClearParameters();
                proc.AddParameters(arguments);
                proc.Start();
                Console.WriteLine($"Результат уравнения: {proc.ReturnConsoleOutput()}");
                break;

            case "6":
                arguments = new string[]
                {
                    Path.Combine(baseDir, "Text.txt"),
                    "bicycle"
                };
                proc.ClearParameters();
                proc.AddParameters(arguments);
                proc.Start();
                Console.WriteLine(proc.ReturnConsoleOutput());
                break;

            case "7":
                IsCicleWorking = false;
                break;

            default:
                Console.WriteLine("Не опознанный символ");
                break;
        }
        Console.WriteLine("\nНажмите любую клавишу, что бы продолжить");
        Console.ReadKey(true);
        Console.Clear();
    }
}
