namespace OnlineStore.AuthService.Core.Exceptions.Registration;

public class UserExistError : BaseErrorException
{
    public UserExistError(string message) : base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "USER_EXIST";
        }
    }
}
