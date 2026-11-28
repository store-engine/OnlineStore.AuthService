namespace OnlineStore.AuthService.Core.Exceptions.User;

public class RoleAssignError: BaseErrorException
{
    public RoleAssignError(string message): base(message)
    {
    }

    public override string ErrorCode
    {
        get
        {
            return "ROLE_ASSIGN_ERROR";
        }
    }
}