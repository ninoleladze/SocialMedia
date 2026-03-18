namespace SocialMedia.Common
{
    public class Result<T>
    {
        public int Status { get; set; }
        public T? Value { get; set; }
        public string? Message { get; set; }

        public Result(int status, T? value, string? message)
        {
            Status = status;
            Value = value;
            Message = message;
        }

        public static Result<T> Ok(T value) => new(200, value, null);
        public static Result<T> BadRequest(string message) => new(400, default, message);
        public static Result<T> NotFound(string message) => new(404, default, message);
    }
}
