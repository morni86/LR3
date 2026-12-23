using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TodoList.Models;
namespace TodoList.ViewModels;
public class TodoViewModel : INotifyPropertyChanged
{
    // Коллекция задач, которая автоматически обновляет интерфейс.
    public ObservableCollection<TodoItem> Tasks { get; set; }
    // Поле для хранения текста новой задачи.
    private string _newTaskTitle = string.Empty;
    // Свойство для привязки поля ввода в интерфейсе.
    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set
        {
            _newTaskTitle = value;
            OnPropertyChanged();
            ((Command)AddTaskCommand).ChangeCanExecute();
        }
    }
    // Команда добавления задачи.
    public ICommand AddTaskCommand { get; }
    // Команда удаления задачи.
    public ICommand DeleteTaskCommand { get; }
    // Команда изменения состояния задачи.
    public ICommand ToggleTaskCommand { get; }
    public TodoViewModel()
    {
        // Пустая коллекция задач.
        Tasks = new ObservableCollection<TodoItem>();
        // Команда добавления.
        AddTaskCommand = new Command(
            AddTask,
            () => !string.IsNullOrWhiteSpace(NewTaskTitle));
        // Команда удаления.
        DeleteTaskCommand = new Command<TodoItem>(DeleteTask);
        // Команда изменения выполнения.
        ToggleTaskCommand = new Command<TodoItem>(ToggleTask);
    }
    // Метод добавления задачи.
    private void AddTask()
    {
        // Проверяем что поле не пустое.
        if (string.IsNullOrWhiteSpace(NewTaskTitle))
            return;
        // Создать новую задачу.
        Tasks.Add(new TodoItem
        {
            Title = NewTaskTitle.Trim(),
            IsCompleted = false
        });
        // Очистить поле ввода.
        NewTaskTitle = string.Empty;
    }
    // Метод удаления задачи.
    private void DeleteTask(TodoItem? task)
    {
        // Если задача существует, удаляем её из коллекции.
        if (task != null)
            Tasks.Remove(task);
    }
    // Метод изменения состояния задачи.
    private void ToggleTask(TodoItem? task)
    {
        // Если задача существует, меняем её состояние на противоположное.
        if (task != null)
            task.IsCompleted = !task.IsCompleted;
    }
    // Событие уведомления об изменении свойств ViewModel.
    public event PropertyChangedEventHandler? PropertyChanged;
    // Метод отправки уведомлений интерфейсу.
    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
