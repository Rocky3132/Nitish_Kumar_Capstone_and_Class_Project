using DoConnectModel.Model;

namespace DoConnectApp.Services
{
    
    
        public interface IAuthService
        {
            string CreateToken(User user);
        
    }
}
