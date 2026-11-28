namespace OnlineStore.AuthService.Core.Exceptions.Registration;

public class AdminRegisteredError : BaseErrorException
{
    public AdminRegisteredError(string message) : base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "ADMIN_EXIST";
        }
    }
}
