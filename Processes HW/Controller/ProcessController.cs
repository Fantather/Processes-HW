using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Processes.Task_1
{
    internal class ProcessController : IDisposable
    {
        public string ExePath;
        private Process? _proc;
        public ProcessStartInfo _startInfo;

        public ProcessController(string exePath)
        {
            ExePath = exePath;
            _startInfo = new ProcessStartInfo
            {
                FileName = ExePath,
                UseShellExecute = false
            };
        }

        public ProcessController(string exePath, string[] args)
        {
            ExePath = exePath;
            _startInfo = new ProcessStartInfo
            {
                FileName = ExePath,
                UseShellExecute = false,
                RedirectStandardOutput = true
            };

            foreach (string arg in args)
            {
                _startInfo.ArgumentList.Add(arg);
            }
        }

        // Создаёт процесс
        public void Start()
        {
            IsProcessAlreadyExists();
            _proc = Process.Start(_startInfo);
        }

        // Создаёт процесс и ожидает нажатия клавиши для его закрытия
        public void StartAndWait()
        {
            Start();

            Console.WriteLine("Нажмите любую клавишу для закрытия процесса");
            Console.ReadKey(true);

            Kill();
        }
        public void AddParameters(string[] args)
        {
            foreach (string arg in args)
            {
                _startInfo.ArgumentList.Add(arg);
            }

            _startInfo.RedirectStandardOutput = true;
        }

        public void ClearParameters()
        {
            _startInfo.ArgumentList.Clear();
            _startInfo.RedirectStandardOutput = false;
        }

        // Вернуть вывод консоли у процесса с параметрами
        public string ReturnConsoleOutput()
        {
            return _proc.StandardOutput.ReadToEnd();
        }

        // Закрывает процесс
        public void Kill()
        {
            _proc.Kill();
        }

        // Пишет с каким кодом был завершён процесс
        public void PrintExitCode()
        {
            Console.WriteLine($"Дочерний процсс завершён с кодом {_proc.ExitCode}");
        }

        // Изменить путь к файлу процесса
        public void ChangePath(string newExePath)
        {
            Dispose();
            ExePath = newExePath;
            _startInfo.FileName = ExePath;
        }

        // Интерфейс Dispose 
        public void Dispose()
        {
            _proc?.Dispose();
        }

        // Проверяет, 
        private void IsProcessAlreadyExists()
        {
            if (_proc is not null)
                Dispose();
        }
    }
}
