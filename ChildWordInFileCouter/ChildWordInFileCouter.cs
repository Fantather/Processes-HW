string path = args[0];          // путь к файлу
string wordToFind = args[1];    // слово для поиска

string text = File.ReadAllText(path);

var words = text
    .Split(new char[] { ' ', '\r', '\n', '\t', ',', '.', '!', '?', ';', ':' },
           StringSplitOptions.RemoveEmptyEntries);

// Считаем совпадения, игнорируя регистр
int count = words.Count(w => string.Equals(w, wordToFind, StringComparison.OrdinalIgnoreCase));

Console.WriteLine($"Слово \"{wordToFind}\" встретилось {count} раз(а)");