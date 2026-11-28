namespace OnlineStore.AuthService.Core.Exceptions.Login;

public class PasswordExpiredError: BaseErrorException
{
    public PasswordExpiredError(string message) : base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "PASSWORD_EXPIRED";
        }
    }
}
