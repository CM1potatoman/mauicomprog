namespace MAUIApp7;
public partial class App : Application
{
    public static StudentRepository StudentRepo { get; private set; } = null!;
    public App(StudentRepository repo)
    {
        InitializeComponent();
        StudentRepo = repo;
    }
    protected override Window CreateWindow(IActivationState? activationState) => new(new MainPage());
}