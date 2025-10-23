using Kernel.DTO;
using Services;

namespace Kernel.Convertors
{
    public static class EnumToStringConvertor
    {
        public static string ToCustomString(SaveType type)
        {
            switch (type)
            {
                case SaveType.TOTAL:
                    return Translator.GetWordFromTranslation("enum-to-string-save-type-total", Translator.CurrentLanguage);
                case SaveType.DIFFERENTIAL:
                    return Translator.GetWordFromTranslation("enum-to-string-save-type-differential", Translator.CurrentLanguage);
                default:
                    return Translator.GetWordFromTranslation("enum-to-string-save-type-unknown", Translator.CurrentLanguage);
            }
        }

        public static string ToCustomString(SaveState state)
        {
            switch (state)
            {
                case SaveState.GETFILES:
                    return Translator.GetWordFromTranslation("enum-to-string-save-state-getfiles", Translator.CurrentLanguage);
                case SaveState.FILTERFILES:
                    return Translator.GetWordFromTranslation("enum-to-string-save-state-filterfiles", Translator.CurrentLanguage);
                case SaveState.SAVE:
                    return Translator.GetWordFromTranslation("enum-to-string-save-state-save", Translator.CurrentLanguage);
                case SaveState.END:
                    return Translator.GetWordFromTranslation("enum-to-string-save-state-end", Translator.CurrentLanguage);
                case SaveState.ERROR:
                    return Translator.GetWordFromTranslation("enum-to-string-save-state-error", Translator.CurrentLanguage);
                default:
                    return Translator.GetWordFromTranslation("enum-to-string-save-state-unknown", Translator.CurrentLanguage);
            }
        }

        public static SaveType StringToEnum(string type)
        {
            if (type == Translator.GetWordFromTranslation("enum-to-string-save-type-total", Translator.CurrentLanguage))
            {
                return SaveType.TOTAL;
            }
            else if (type == Translator.GetWordFromTranslation("enum-to-string-save-type-differential", Translator.CurrentLanguage))
            {
                return SaveType.DIFFERENTIAL;
            }

            return SaveType.TOTAL;
        }
    }
}
