using static WebApplication3.Task;

var view = new ConsoleView();

// Работа с заметками (Задания 1-2)
var noteCtrl = new DataController<Note>(view);
noteCtrl.Add(new Note { Title = "Учеба", Text = "Сдать MVC", CreatedDate = DateTime.Now, Tags = new() { "ASP.NET", "C#" } });
noteCtrl.SaveAsJson("notes.json");
noteCtrl.SaveAsXml("notes.xml");

// Работа с контактами (Задания 3-4)
var contactCtrl = new DataController<Contact>(view);
contactCtrl.Add(new Contact { Name = "Алексей", Phone = "8900123", Email = "alex@mail.ru", Description = "Куратор" });
contactCtrl.ShowAll();
contactCtrl.SaveAsJson("contacts.json");
