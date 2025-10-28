1/ Setup project

dotnet new mvc -o GradeSystemWeb

_ mvc → creates a Model-View-Controller web app (perfect for C#, HTML, CSS, JS)
_ -o GradeSystemWeb → creates a folder named GradeSystemWeb

2/ Run project

_ cd GradeSystemWeb
_ code .
_ dotnet run

3/ Folder Structure

| Folder/File    | Purpose                                         |
| -------------- | ----------------------------------------------- |
| `Controllers/` | Backend logic (C#)                              |
| `Models/`      | Data classes (like `Student.cs`)                |
| `Views/`       | HTML-like pages (`.cshtml` files)               |
| `wwwroot/`     | Static files — your **CSS**, **JS**, and images |
| `Program.cs`   | App entry point                                 |
