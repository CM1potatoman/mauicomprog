using MAUIApp7.Models;
namespace MAUIApp7;
public partial class MainPage : ContentPage
{
    private bool busy;
    public MainPage() { InitializeComponent(); }
    private async void OnNewButtonClicked(object sender, EventArgs e)
    {
        if (busy) return;
        busy = true;
        try
        {
            statusMessage.Text = "";
            await App.StudentRepo.AddNewStudent(newStudent.Text);
            statusMessage.Text = App.StudentRepo.StatusMessage;
        }
        finally { busy = false; }
    }
    private async void OnGetButtonClicked(object sender, EventArgs e)
    {
        if (busy) return;
        busy = true;
        try
        {
            statusMessage.Text = "";
            List<Student> section = await App.StudentRepo.GetSection();
            sectionList.ItemsSource = section;
            statusMessage.Text = App.StudentRepo.StatusMessage;
        }
        finally { busy = false; }
    }
}