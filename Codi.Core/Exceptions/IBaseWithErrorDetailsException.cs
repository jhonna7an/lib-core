using Codi.Core.ErrorPropagation;

namespace Codi.Core.Exceptions
{
    public interface IBaseWithErrorDetailsException : IBaseException
    {
        public List<ErrorPropagationDetailViewModel> ErrorDetails { get; set; }
    }
}
