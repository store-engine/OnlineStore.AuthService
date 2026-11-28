namespace OnlineStore.AuthService.Core.Exceptions.Login;

public class LoginError : BaseErrorException
{
    public LoginError(string message) : base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "LOGIN_FAILED";
        }
    }
}

