using System;

namespace TestApp.Services;

public interface IClosableDialog
{
    string Title => string.Empty;
    event Action<bool?>? RequestClose;
}