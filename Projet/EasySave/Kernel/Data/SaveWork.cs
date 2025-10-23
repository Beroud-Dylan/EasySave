using Services;

namespace Kernel.Data
{
    /// <summary>
    /// Enumeration that specifies the type of saves the program is able to do.
    /// </summary>
    public enum SaveType
    {
        DIFFERENTIAL = 0,
        TOTAL = 1
    }

    /// <summary>
    /// Class used to store informations about a save to make.
    /// </summary>
    public class SaveWork : ISaveable
    {
        public int Number { get; set; }
        public string Name { get; set; }
        public string SourcePath { get; set; }
        public string DestPath { get; set; }
        public SaveType Type { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is SaveWork other)
            {
                return this == other;
            }
            return false;
        }
        public override int GetHashCode()
        {
            return Name?.GetHashCode() ?? 0;
        }
        /// <summary>
        /// Function used to compare whether or not two instances of SaveWork are the same.
        /// </summary>
        /// <param name="left">The left handside SaveWork instance.</param>
        /// <param name="right">The right handside SaveWork instance.</param>
        public static bool operator ==(SaveWork left, SaveWork right)
        {
            // If the two instances point the same reference, then they are the same
            if (ReferenceEquals(left, right))
            {
                return true;
            }
            // If either one of them is null, then they can't be equal
            if (left is null || right is null)
            {
                return false;
            }

            // Else, it depends whether or not they have the same name
            return left.Name == right.Name;
        }
        public static bool operator !=(SaveWork left, SaveWork right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Function used to display the class in a more user-friendly way.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Format(Translator.GetWordFromTranslation("save-work-to-string", Translator.CurrentLanguage), Number, Name, SourcePath, DestPath, EnumToStringConvertor.ToCustomString(Type));
        }
    }
}
