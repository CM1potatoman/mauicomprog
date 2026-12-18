09 LMS Activity 1 - Passing Data from Controllers to Views

WINDOWS ONE-CLICK RUN
1. Extract the entire ZIP into a folder.
2. Double-click CLICK_TO_RUN.bat.
3. Wait for the browser to open. The page will say Welcome and list Hello Cenika four times.
4. Keep the command window open while viewing the output. Close it or press Ctrl+C to stop.

Requirement: .NET 9 SDK. No Visual Studio or SQL database required.
If the browser does not open, visit:
http://localhost:5075/MyMVC/Welcome?name=Cenika&numtimes=4

To test a different name, change Cenika in the URL to Yu%20Takasaki.
Change numtimes to display a different number of greetings.

SOURCE FILES
MyMVCMovieApp/Controllers/MyMVCController.cs
MyMVCMovieApp/Views/MyMVC/Welcome.cshtml
MyMVCMovieApp/Views/Shared/_Layout.cshtml
MyMVCMovieApp/Program.cs
MyMVCMovieApp/MyMVCMovieApp.csproj

Legacy_MVC5 contains the controller and view for the original MVC 5 handout.
The runnable project uses modern ASP.NET Core MVC with .NET 9.
