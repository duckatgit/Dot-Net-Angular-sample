namespace Web.Application.Common.Models
{
    public class Result
    {
        internal Result(bool succeeded, IEnumerable<string> errors)
        {
            success = succeeded;
            Errors = errors.ToArray();
        }
        internal Result(bool succeeded, dynamic data, IEnumerable<string> errors)
        {
            success = succeeded;
            Data = data;
            Errors = errors.ToArray();
        }
        public dynamic? Data { get; set; }
        public bool success { get; set; }
        public string[] Errors { get; set; }

        public static Result Success()
        {
            return new Result(true, Array.Empty<string>());
        }
        public static Result Success<T>(T data)
        {
            return new Result(true, data, Array.Empty<string>());
        }

        public static Result Failure(IEnumerable<string> errors)
        {
            return new Result(false, errors);
        }

    }
}