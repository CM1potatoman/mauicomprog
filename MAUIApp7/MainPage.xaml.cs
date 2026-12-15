using MAUIApp7.Models;

namespace MAUIApp7;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnNewButtonClicked(object sender, EventArgs e)
    {
        statusMessage.Text = "";
        await App.StudentRepo.AddNewStudent(newStudent.Text);
        statusMessage.Text = App.StudentRepo.StatusMessage;
    }

    private async void OnGetButtonClicked(object sender, EventArgs e)
    {
        statusMessage.Text = "";
        List<Student> section = await App.StudentRepo.GetSection();
        sectionList.ItemsSource = section;
    }
}