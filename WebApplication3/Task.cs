using System.Text.Json;
using System.Xml.Serialization;

namespace WebApplication3
{
    public class Task
    {
        public class Note
        {
            public string Title { get; set; }
            public string Text { get; set; }
            public DateTime CreatedDate { get; set; }
            public List<string> Tags { get; set; } = new();

            public override string ToString() => $"[{CreatedDate:dd.MM.yyyy}] {Title}: {Text} (Теги: {string.Join(", ", Tags)})";
        }

        public class Contact
        {
            public string Name { get; set; }
            public string Phone { get; set; }
            public string AltPhone { get; set; }
            public string Email { get; set; }
            public string Description { get; set; }

            public override string ToString() => $"{Name} | Тел: {Phone} | Email: {Email}";
        }

        public class ConsoleView
        {
            public void DisplayItems<T>(IEnumerable<T> items)
            {
                Console.WriteLine($"\n--- Список {typeof(T).Name} ---");
                foreach (var item in items) Console.WriteLine(item);
            }

            public void ShowMessage(string message) => Console.WriteLine($"[LOG]: {message}");
        }

        public class DataController<T> where T : class
        {
            private List<T> _items = new();
            private readonly ConsoleView _view;

            public DataController(ConsoleView view) => _view = view;

            public void Add(T item) => _items.Add(item);

            // Сохранение в JSON
            public void SaveAsJson(string path)
            {
                string json = JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
                _view.ShowMessage($"Данные сохранены в JSON: {path}");
            }

            // Загрузка из JSON
            public void LoadFromJson(string path)
            {
                if (!File.Exists(path)) return;
                string json = File.ReadAllText(path);
                _items = JsonSerializer.Deserialize<List<T>>(json) ?? new();
                _view.ShowMessage("Данные успешно загружены из JSON.");
            }

            // Сохранение в XML 
            public void SaveAsXml(string path)
            {
                var serializer = new XmlSerializer(typeof(List<T>));
                using var writer = new StreamWriter(path);
                serializer.Serialize(writer, _items);
                _view.ShowMessage($"Данные сохранены в XML: {path}");
            }

            public void ShowAll() => _view.DisplayItems(_items);
        }


    }
}
