using System.Text.Json.Serialization;

namespace Codi.Core.ErrorPropagation
{
    public class ErrorPropagationDetailViewModel
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonIgnore]
        private ErrorPropagationDetailTypesEnum _errorPropagationDetailTypeEnum { get; set; }

        [JsonIgnore]
        public ErrorPropagationDetailTypesEnum ErrorPropagationDetailTypeEnum
        {
            get => _errorPropagationDetailTypeEnum;
            set
            {
                _errorPropagationDetailType = value.GetDescription();
                _errorPropagationDetailTypeEnum = value;
            }
        }

        [JsonIgnore]
        private string _errorPropagationDetailType { get; set; }

        [JsonPropertyName("errorPropagationDetailType")]
        public string ErrorPropagationDetailType
        {
            get => _errorPropagationDetailType;
        }

        private string _message;

        [JsonPropertyName("message")]
        public string Message
        {
            get => _message == string.Empty && Exception != null ? Exception.Message : _message;
            set => _message = value;
        }

        [JsonPropertyName("target")]
        public string Target { get; set; }


        [JsonPropertyName("value")]
        public string Value { get; set; }

        [JsonIgnore]
        public Exception Exception { get; set; }

        public ErrorPropagationDetailViewModel()
        {

        }

        private ErrorPropagationDetailViewModel(string message, string title = null)
        {
            Message = message;
            Title = title;
        }

        private ErrorPropagationDetailViewModel(string message, ErrorPropagationDetailTypesEnum type)
        {
            ErrorPropagationDetailTypeEnum = type;
            Message = message;
        }

        private ErrorPropagationDetailViewModel(string field, string message, ErrorPropagationDetailTypesEnum detailType)
        {
            Message = message;
            Target = field;
            ErrorPropagationDetailTypeEnum = detailType;
        }

        private ErrorPropagationDetailViewModel(string field, string message, ErrorPropagationDetailTypesEnum detailType, string value)
        {
            Message = message;
            Target = field;
            ErrorPropagationDetailTypeEnum = detailType;
            Value = value;
        }

        public static ErrorPropagationDetailViewModel Instance(string field, string message, ErrorPropagationDetailTypesEnum detailType)
            => new(field, message, detailType);

        public static ErrorPropagationDetailViewModel Instance(string message, ErrorPropagationDetailTypesEnum type)
            => new(message, type);

        public static ErrorPropagationDetailViewModel Instance(string field, string message, ErrorPropagationDetailTypesEnum detailType, string value)
            => new(field, message, detailType, value);

        public static ErrorPropagationDetailViewModel Instance(string message, string title = null)
            => new(message, title);
    }
}
