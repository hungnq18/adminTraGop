using Core.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class C_User
    {
        public static UserResponse GetUserByToken(DataEntities de, string token) 
        {
            if (string.IsNullOrEmpty(token))
                return new UserResponse { Status = false, Message = "Not Authorized" };
            token = token.Replace("Bearer ", string.Empty);
            var jwt = Tool.DeJwtToken(token);
            if (jwt == null)
                return new UserResponse { Status = false, Message = "Login session has expired !" };
            var _id = jwt.Payload.ToList().Single(p => p.Key == "nameid").Value;
            {
                var id = _id.ToString();
                var user = de.AspNetUsers.FirstOrDefault(p => p.Id == id);
                if (user != null)
                {
                    var date = Tool.ConvertTimeStampToDateTime((double)jwt.Payload.Expiration);
                    if (date < DateTime.Now)
                        return new UserResponse { Status = false, Message = "Login session has expired !" };

                    var userInfo = new UserInfo
                    {
                        Id = user.Id,
                        Username = user.UserName,
                        Email = user.Email,
                        FullName = user.FullName,
                        CreatedAt = user.DateCreate,
                        UpdatedAt = user.UpdatedDate,
                        IsActive = user.IsActive,
                        PhoneNumber = user.PhoneNumber,
                        // có thể thêm các trường khác nếu cần
                    };
                    return new UserResponse { Status = true, Message = "Success !", Result = userInfo };
                }
            }
            return new UserResponse { Status = false, Message = "Token invalid !" };
        }
    }
}
