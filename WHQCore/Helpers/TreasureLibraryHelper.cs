using System.Collections.Concurrent;
using System.Reflection;
using WHQCore.Models;

namespace WHQCore.Helpers
{
    public static class TreasureLibraryHelper
    {
        private static readonly ConcurrentDictionary<Type, List<MagicItemData>> Cache = new();

        /// <summary>
        /// Gets all MagicItemData entries from a static library class using reflection.
        /// Results are cached per library type to avoid repeated reflection scans.
        /// </summary>
        public static IEnumerable<MagicItemData> GetAllItemsFromLibrary(Type libraryType)
        {
            return Cache.GetOrAdd(libraryType, BuildLibraryItems);
        }

        private static List<MagicItemData> BuildLibraryItems(Type libraryType)
        {
            if (!libraryType.IsAbstract || !libraryType.IsSealed) // static class check
                throw new ArgumentException($"{libraryType.Name} must be a static class.");

            return libraryType
                .GetProperties(BindingFlags.Public | BindingFlags.Static)
                .Where(p => p.PropertyType == typeof(MagicItemData))
                .Select(p => p.GetValue(null) as MagicItemData)
                .OfType<MagicItemData>()
                .ToList();
        }

        /// <summary>
        /// Gets an item from a library by its D66 table result.
        /// </summary>
        public static MagicItemData? GetByD66(Type libraryType, int d66Result)
        {
            return GetAllItemsFromLibrary(libraryType)
                .FirstOrDefault(i => i.TreasureTableDiceResults.Contains(d66Result));
        }
    }
}