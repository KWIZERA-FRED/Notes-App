namespace NotesApi.DTOs
{

//Register user data layer object    
    public class RegisterDto
    {
        public string Username{get;set;} = string.Empty;
        public string Email{get;set;} = string.Empty;
        public string Password{get;set;} = string.Empty;


    }

//login user data layer object
    public class LoginDto
    {
        public string Email{get;set;} = string.Empty;
        public string Password{get;set;} = string.Empty;
    
    }

//Authentication DTO
    public class AuthResponseDto
    {
        public string Token{get;set;} = string.Empty;
        public string Username{get;set;} = string.Empty;
        public string Email{get;set;} = string.Empty;
    }

}