using System.Text.Json.Serialization;

namespace Codi.Core.ErrorPropagation
{
    public class ErrorPropagationViewModel
    {
        [JsonPropertyName("statusCode")]
        public int StatusCode { get; set; }

        [JsonPropertyName("reasonCode")]
        public string ReasonCode { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("hasPreconditionedHandling")]
        public bool HasPreconditionedHandling { get; set; }

        [JsonPropertyName("source")]
        public ErrorSourceViewModel? Source { get; set; }

        [JsonPropertyName("errors")]
        public List<ErrorPropagationDetailViewModel> Errors { get; set; }

        public ErrorPropagationViewModel()
        {
        }

        private ErrorPropagationViewModel(string message, bool hasPreconditionedHandling = false)
        {
            Message = message;
            HasPreconditionedHandling = hasPreconditionedHandling;
            Errors = new List<ErrorPropagationDetailViewModel>();
        }

        private ErrorPropagationViewModel(string message, int statusCode, bool hasPreconditionedHandling = false)
        {
            Message = message;
            StatusCode = statusCode;
            HasPreconditionedHandling = hasPreconditionedHandling;
            Errors = new List<ErrorPropagationDetailViewModel>();
        }

        private ErrorPropagationViewModel(string message, int statusCode, string reasonCode, bool hasPreconditionedHandling = false)
        {
            Message = message;
            StatusCode = statusCode;
            ReasonCode = reasonCode;
            HasPreconditionedHandling = hasPreconditionedHandling;
            Errors = new List<ErrorPropagationDetailViewModel>();
        }

        public void AddModelError(string field, string message, ErrorPropagationDetailTypesEnum detailType)
            => Errors.Add(ErrorPropagationDetailViewModel.Instance(field, message, detailType));

        [JsonIgnore]
        public bool IsValid
        {
            get { return !Errors.Any(); }
        }

        public static ErrorPropagationViewModel Instance(string message, bool hasPreconditionedHandling = false)
            => new(message, hasPreconditionedHandling);

        public static ErrorPropagationViewModel Instance(string message, int statusCode, bool hasPreconditionedHandling = false)
            => new(message, statusCode, hasPreconditionedHandling);

        public static ErrorPropagationViewModel Instance(string message, int statusCode, string reasonCode, bool hasPreconditionedHandling = false)
            => new(message, statusCode, reasonCode, hasPreconditionedHandling);
    }
}
