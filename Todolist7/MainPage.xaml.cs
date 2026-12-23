using TodoList.ViewModels;
namespace Todolist7;
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new TodoViewModel();
    }
}