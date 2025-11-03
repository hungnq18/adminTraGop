using Core.Models.Response;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Tool
    {
        public static JwtSecurityToken DeJwtToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(C_Config.KeyJWT)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                return jwtToken;
            }
            catch
            {
                return null;
            }
        }
        public static string EnJwtToken(IEnumerable<Claim> claim, DateTime exp)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var keySign = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(C_Config.KeyJWT)), SecurityAlgorithms.HmacSha256Signature);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                //new[] { new Claim("email", "test@gmail.com") }
                Subject = new ClaimsIdentity(claim),
                Expires = exp,
                SigningCredentials = keySign
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var kq = tokenHandler.WriteToken(token);
            return kq;
        }
        public static DefaultResponse SendMail(string title, string detail, string email, Dictionary<string, string> param = null)
        {
            if(param != null)
            {
                foreach (KeyValuePair<string, string> p in param)
                {
                    detail = detail.Replace("{" + p.Key + "}", p.Value);
                }
            }
            try
            {
                using (var de = new DataEntities())
                {
                    var config = de.Configs.AsNoTracking().AsNoTracking().FirstOrDefault();
                    if(config == null) return new DefaultResponse
                    {
                        Status = false,
                        Message = "Email configuration not found"
                    };
                    MailMessage EmailMsg = new MailMessage
                    {
                        From = new MailAddress(config.GmailAccount, config.CompanyName),
                        Subject = title,
                        Body = detail,
                        IsBodyHtml = true,
                        Priority = MailPriority.Normal
                    };
                    EmailMsg.To.Add(new MailAddress(email));
                    SmtpClient SMTP = new SmtpClient()
                    {
                        Host = config.SMTP,
                        Port = (int)(config.Port ?? 25),
                        EnableSsl = true,
                        DeliveryMethod = SmtpDeliveryMethod.Network,
                        UseDefaultCredentials = false,
                        Credentials = new NetworkCredential(config.GmailAccount, config.GmailPassword)
                    };

                    SMTP.Send(EmailMsg);

                    return new DefaultResponse
                    {
                        Status = true,
                        Message = "Success"
                    };
                }
            }
            catch (Exception ex)
            {
                return new DefaultResponse
                {
                    Status = false,
                    Message = ex.Message
                };
            }
        }
        public static string GetRandomString(int maxSize)
        {
            var chars = "ABCDEFGHKMNPQRSTUVWXYZ123456789".ToCharArray();
            byte[] data = new byte[1];
            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetNonZeroBytes(data);
                data = new byte[maxSize];
                crypto.GetNonZeroBytes(data);
            }
            StringBuilder result = new StringBuilder(maxSize);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            return result.ToString();
        }
        public static string GetRandomNumber(int maxSize)
        {
            var chars = "0123456789".ToCharArray();
            byte[] data = new byte[1];
            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetNonZeroBytes(data);
                data = new byte[maxSize];
                crypto.GetNonZeroBytes(data);
            }
            StringBuilder result = new StringBuilder(maxSize);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            return result.ToString();
        }
        public static DateTime ConvertTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dtDateTime;
        }
    }
}
