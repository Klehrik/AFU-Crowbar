using MelonLoader;

namespace Crowbar.Extensions;

public static class MelonPreferencesExtensions
{
    /// <summary>
    /// Creates a new entry with the given identifier, or overwrites the existing one. <br></br>
    /// </summary>
    /// <param name="identifier">The entry identifier.</param>
    /// <param name="value">The value to write.</param>
    public static MelonPreferences_Entry<T> OverwriteEntry<T>(this MelonPreferences_Category category, string identifier, T value)
    {
        if (!category.HasEntry(identifier))
        {
            return category.CreateEntry<T>(identifier, value);
        }
        var entry = category.GetEntry<T>(identifier);
        entry.Value = value;
        return entry;
    }
}