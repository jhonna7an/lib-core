using System.ComponentModel;
using System.Reflection;

namespace Codi.Core.ErrorPropagation
{
    public static class ErrorPropagationExtension
    {
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }

        //public static ErrorPropagationViewModel FromModelState(this ErrorPropagationViewModel errorPropagation, ModelStateDictionary modelState)
        //{
        //    foreach (string key in modelState.Keys)
        //    {
        //        foreach (ModelError error in modelState[key]!.Errors)
        //            errorPropagation.AddModelError(key, error.ErrorMessage, ErrorPropagationDetailTypesEnum.Validation);
        //    }

        //    return errorPropagation;
        //}

        public static ErrorPropagationViewModel AddDetail(
            this ErrorPropagationViewModel errorPropagation,
            string message,
            ErrorPropagationDetailTypesEnum detailType
        )
        {
            errorPropagation.Errors.Add(ErrorPropagationDetailViewModel.Instance(message, detailType));

            return errorPropagation;
        }

        public static ErrorPropagationViewModel AddDetail(
            this ErrorPropagationViewModel errorPropagation,
            string message,
            List<ErrorPropagationDetailViewModel> errorPropagationDetails)
        {
            errorPropagation.Message = message;
            errorPropagation.Errors = errorPropagationDetails;
            return errorPropagation;
        }
    }
}
