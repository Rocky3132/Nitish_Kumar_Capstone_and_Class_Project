namespace MyModels
{
    
    
        public class UserService
        {
            private readonly IUserInfo _repo;

            public UserService(IUserInfo repo)
            {
                _repo = repo;
            }

            public bool HasUsers()
            {
                return _repo.GetUserCount() > 0;
            }
        
    }
}
