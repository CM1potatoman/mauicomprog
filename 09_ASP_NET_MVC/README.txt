09 LMS Activity 1 - Passing Data from Controllers to Views

The screenshots use OLD ASP.NET MVC 5 (.NET Framework):
- If you already have the original MVC 5 school project, copy the files in Legacy_MVC5 into it:
  Controllers/MyMVCController.cs
  Views/MyMVC/Welcome.cshtml
- Build your existing project, then use /MyMVC/Welcome?name=Cenika&numTimes=4 on its localhost URL.

If you need a COMPLETE, runnable project with modern .NET 9:
- Open MyMVCMovieApp/MyMVCMovieApp.csproj in Visual Studio 2022 with .NET 9 and ASP.NET workload installed.
- Or from inside MyMVCMovieApp run:
    dotnet run --urls http://localhost:5075
- Visit http://localhost:5075/MyMVC/Welcome?name=Cenika&numTimes=4
- You should see Welcome, then Hello Cenika four times.

The modern project uses IActionResult instead of MVC 5's ActionResult.
It is a website, not an Android app. No APK is involved.
