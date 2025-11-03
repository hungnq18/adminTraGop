using System.ComponentModel;

namespace Core.Models.Request
{
    public class LoginRequest
    {
        [DefaultValue("dungvu123")]
        public string UserName { get; set; }
        [DefaultValue("123456")]
        public string Password { get; set; }
        public bool RememberMe { get; set; } = false;

    }
}
