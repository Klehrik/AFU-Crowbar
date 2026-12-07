using MelonLoader;

namespace Crowbar;

public static class Extensions
{
    /// <summary>
    /// Creates a new entry with the given identifier, or overwrites the existing one. <br></br>
    /// </summary>
    /// <param name="identifier">The entry identifier.</param>
    /// <param name="value">The value to write.</param>
    public static MelonPreferences_Entry<T> OverwriteEntry<T>(this MelonPreferences_Category category, string identifier, T value)
    {
        // Why doesn't this exist
        MelonPreferences_Entry<T> entry;
        if (!category.HasEntry(identifier))
        {
            entry = category.CreateEntry<T>(identifier, value);
        }
        else
        {
            entry = category.GetEntry<T>(identifier);
            entry.Value = value;
        }
        return entry;
    }
}