using System.ComponentModel;

namespace Codi.Core.ErrorPropagation
{
    public enum ErrorPropagationDetailTypesEnum
    {
        [Description("Business")]
        Business = 1,

        [Description("Validation")]
        Validation = 2,

        [Description("Security")]
        Security = 3,

        [Description("Internal")]
        Internal = 4,

        [Description("Database")]
        Database = 5,

        [Description("Unhandled")]
        Unhandled = 6,

        [Description("Environment")]
        Environment = 7
    }
}
