# AvaShell Lab

AvaShell Lab is Dargianz’s open-source workspace for trying new ideas for [AvaShell](https://github.com/Dargianz/Avalonia-Shell-FE) and [Mjonir](https://github.com/Dargianz/Mjonir).

## Run the app

The solution was created with [Mjonir.Templates](https://www.nuget.org/packages/Mjonir.Templates) and targets .NET 10. The shared UI is in `AvaShellLab/`. Its Desktop, Browser, Android, and iOS projects use the Mjonir version in `Directory.Packages.props`.

From the repository root, run the target you want to work on.

```sh
dotnet run --project AvaShellLab.Desktop
dotnet run --project AvaShellLab.Browser
```

For browser publishing, native mobile workloads, and platform requirements, see the [Mjonir cross-platform guide](https://github.com/Dargianz/Mjonir/blob/stable/docs/getting-started-xplat.md).

## License

The MIT License (MIT)

Copyright (c) 2026 Dargianz

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
