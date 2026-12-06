using System.Security.Cryptography;
using System.Text;
using TatumBank.BLL.Accounts.Interface;

namespace TatumBank.BLL.Accounts.Services
{
    public class AccountNumberGenerator: IAccountNumberGenerator
    {
        public string Generate()
        {
            var builder = new StringBuilder();
            int length = 10;
            for (int i = 0; i < length; i++)
            {
                int digit = RandomNumberGenerator.GetInt32(0, 9);
                builder.Append(digit);
            }

            return builder.ToString();
        }
    }
}
