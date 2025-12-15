namespace UsersApi.Models
{
  public class ServiceResult<T>
  {
    public T? Data { get; set; }
    public bool Success { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public ServiceErrorType ErrorType { get; set; } = ServiceErrorType.None;
  }
  public enum ServiceErrorType
    {
      None,
      NotFound, // 404
      Conflict, // 409
      Validation, // 400
      InternalError // 500
    }
}