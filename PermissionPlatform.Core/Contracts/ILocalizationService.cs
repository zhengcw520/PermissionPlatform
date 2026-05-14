using System.ComponentModel;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Core.Contracts;

public interface ILocalizationService : INotifyPropertyChanged
{
    event EventHandler? LanguageChanged;

    string CurrentCulture { get; }

    IReadOnlyList<LanguageOption> AvailableLanguages { get; }

    string this[string key] { get; }

    void SetLanguage(string cultureName);
}
