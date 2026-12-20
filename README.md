# Defement.FilesAndDirectories

A small .NET library for safely reading text files, including file and `FileInfo` overloads.

### Usage

```csharp
using System.IO;
using System.Text;
using Defement.FilesAndDirectories;

string text = FileExplore.OpenAndReadText(@"C:\temp\example.txt");
string utf8Text = FileExplore.OpenAndReadText(
    @"C:\temp\example.txt",
    Encoding.UTF8);

var file = new FileInfo(@"C:\temp\example.txt");
string fileText = file.OpenAndReadText();
string fileUtf8Text = file.OpenAndReadText(Encoding.UTF8);
```

If reading the original file fails, the library attempts a temporary copy in the application's base directory and deletes the copy afterward.

---

### Target frameworks:

- .NET Core 3.0;
- .NET Core 1.0;
- .NET Framework 4.6.2;
- .NET Framework 4.6;
- .NET Standard 2.1;
- .NET Standard 2.0;
- .NET Standard 1.3.

---

### License

Licensed under the MIT License. See [LICENSE.md](LICENSE.md) for details.