namespace Ilanga.InformationSystem.Domain.Constants
{
    /// <summary>
    /// Provides recommended standard lengths for database columns.
    /// All lengths are multiples of 8 for consistency and performance.
    /// Use these constants when configuring entity properties in EF Core or other ORMs.
    /// </summary>
    public static class DbColumnLengths
    {
        #region Very Short Columns

        /// <summary>
        /// Very short string columns (e.g., single-character flags, status codes).
        /// Typically used for columns storing 1-8 characters.
        /// </summary>
        public const int VeryShort = 8;

        /// <summary>
        /// Short string columns (e.g., 2-16 character codes or abbreviations).
        /// </summary>
        public const int Short = 16;

        /// <summary>
        /// Medium-short string columns (e.g., small labels, short identifiers).
        /// </summary>
        public const int MediumShort = 32;

        #endregion

        #region Medium Columns

        /// <summary>
        /// Standard medium-length string columns (e.g., first names, last names).
        /// </summary>
        public const int Medium = 64;

        /// <summary>
        /// Medium-long string columns (e.g., usernames, email addresses).
        /// </summary>
        public const int MediumLong = 128;

        #endregion

        #region Long Columns

        /// <summary>
        /// Long string columns (e.g., descriptions, messages, comments).
        /// </summary>
        public const int Long = 256;

        /// <summary>
        /// Very long string columns (e.g., detailed notes or extended descriptions).
        /// </summary>
        public const int VeryLong = 512;

        /// <summary>
        /// Extra-long string columns for large text fields (e.g., JSON data, logs).
        /// </summary>
        public const int ExtraLong = 1024;

        #endregion

        #region Unique Identifiers

        /// <summary>
        /// Standard GUID string length (e.g., "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx").
        /// </summary>
        public const int Guid = 36;

        /// <summary>
        /// Alias for GUID string length for clarity in database schema.
        /// </summary>
        public const int Uuid = 36;

        #endregion

        #region Notes

        // All lengths are character counts suitable for VARCHAR columns.
        // Use semantic property names to improve readability and maintainability.
        // Adjust these values if specific database requirements demand it.

        #endregion
    }
}
