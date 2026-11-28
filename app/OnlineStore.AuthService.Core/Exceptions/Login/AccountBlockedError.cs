namespace OnlineStore.AuthService.Core.Exceptions.Login;

public class AccountBlockedError: BaseErrorException
{
    public AccountBlockedError(string message) : base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "ACCOUNT_BLOCKED";
        }
    }
}
