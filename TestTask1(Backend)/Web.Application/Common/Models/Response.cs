using System.Net;

namespace Web.Application.Common.Models
{
    public class Response<T>
    {
        public HttpStatusCode StatusCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

    }
}
