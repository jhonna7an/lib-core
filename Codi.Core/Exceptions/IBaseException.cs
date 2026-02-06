using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;

namespace Codi.Core.Exceptions
{
    public interface IBaseException
    {
        public int StatusCode { get; }
        public ExceptionStack ExceptionStack { get; set; }
        public ErrorPropagationDetailTypesEnum ErrorPropagationDetailType { get; }
    }
}
