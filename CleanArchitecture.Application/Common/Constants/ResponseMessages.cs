namespace CleanArchitecture.Application.Common.Constants;

public static class ResponseMessages
{
    // Generic result messages (used by SuccessResponse / ErrorResponse).
    public const string Ok = "General.Ok";
    public const string Created = "General.Created";
    public const string Accepted = "General.Accepted";
    public const string NoContent = "General.NoContent";

    public const string BadRequest = "General.BadRequest";
    public const string Unauthorized = "General.Unauthorized";
    public const string Forbidden = "General.Forbidden";
    public const string NotFound = "General.NotFound";
    public const string ServerError = "General.ServerError";

    public static class General
    {
        public const string InternalServerError = "General.InternalServerError";
        public const string Unauthorized = "General.Unauthorized";
    }

    // Sample feature messages — follow this pattern for your own features.
    public static class Auth
    {
        public const string InvalidCredentials = "Auth.InvalidCredentials";
        public const string InvalidRefreshToken = "Auth.InvalidRefreshToken";
        public const string LoginSuccessful = "Auth.LoginSuccessful";
    }

    public static class Users
    {
        public const string NotFound = "Users.NotFound";
        public const string Created = "Users.Created";
        public const string Updated = "Users.Updated";
        public const string Deleted = "Users.Deleted";
    }
}
