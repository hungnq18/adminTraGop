using Core;
using Core.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ReferralController : ControllerBase
    {
        // ═══════════════════════════════════════════════════════════════
        // GET REFERRAL INFO - Lấy thông tin referral của user
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy thông tin referral và thống kê tổng quan
        /// </summary>
        [HttpGet("GetReferralInfo")]
        public IActionResult GetReferralInfo([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new DefaultResponse { Status = false, Message = "Token không được để trống." });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return Unauthorized(new DefaultResponse { Status = false, Message = userInfo.Message });

                var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userInfo.Result.Id);
                if (user == null)
                    return NotFound(new DefaultResponse { Status = false, Message = "Không tìm thấy user." });

                    // Get sponsor info
                    var sponsor = db.AspNetUsers.FirstOrDefault(u => u.Id == user.SponsorId);

                    // Count direct referrals (F1)
                    var totalDirectReferrals = db.AspNetUsers.Count(u => u.SponsorId == user.Id);

                    // Count total team members (all levels) using Node Pattern
                    var totalTeamMembers = db.AspNetUsers.Count(u => 
                        u.SponsorNode.StartsWith(user.SponsorNode) && 
                        u.Id != user.Id);

                    // Calculate total commission earned
                    var totalCommission = db.UserTransactions
                        .Where(t => t.UserId == user.Id && t.CommissionType.HasValue && t.Status == true)
                        .Sum(t => t.Amount ?? 0);

                    // Calculate monthly commission
                    var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    var monthlyCommission = db.UserTransactions
                        .Where(t => t.UserId == user.Id && 
                                   t.CommissionType.HasValue && 
                                   t.Status == true &&
                                   t.DateCreate >= firstDayOfMonth)
                        .Sum(t => t.Amount ?? 0);

                    var response = new ReferralInfoResponse
                    {
                        UserId = user.Id,
                        UserName = user.UserName,
                        FullName = user.FullName,
                        ReferralCode = user.ReferralCode,
                        ReferralLink = $"{C_Config.Domain}/register?ref={user.ReferralCode}",
                        SponsorId = user.SponsorId,
                        SponsorName = sponsor?.UserName,
                        SponsorFullName = sponsor?.FullName,
                        SponsorNode = user.SponsorNode,
                        SponsorFloor = user.SponsorFloor ?? 0,
                        TotalDirectReferrals = totalDirectReferrals,
                        TotalTeamMembers = totalTeamMembers,
                        TotalCommissionEarned = totalCommission,
                        MonthlyCommission = monthlyCommission,
                        JoinDate = user.DateCreate
                    };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy thông tin referral thành công",
                    Result = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET DOWNLINE - Lấy danh sách downline
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách downline (có phân trang)
        /// </summary>
        [HttpGet("GetDownline")]
        public IActionResult GetDownline(
            [FromHeader] string Authorization,
            [FromQuery] int? level = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string search = null)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new DefaultResponse { Status = false, Message = "Token không được để trống." });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return Unauthorized(new DefaultResponse { Status = false, Message = userInfo.Message });

                var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userInfo.Result.Id);
                if (user == null)
                    return NotFound(new DefaultResponse { Status = false, Message = "Không tìm thấy user." });

                    // ⚡ NODE PATTERN - Query all downlines
                    var query = db.AspNetUsers
                        .Where(u => u.SponsorNode.StartsWith(user.SponsorNode) && u.Id != user.Id);

                    // Filter by level if specified
                    if (level.HasValue)
                    {
                        var targetFloor = user.SponsorFloor + level.Value;
                        query = query.Where(u => u.SponsorFloor == targetFloor);
                    }

                    // Search by name/email/phone
                    if (!string.IsNullOrEmpty(search))
                    {
                        query = query.Where(u => 
                            u.UserName.Contains(search) || 
                            u.FullName.Contains(search) ||
                            u.Email.Contains(search) ||
                            u.PhoneNumber.Contains(search));
                    }

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                    var downlines = query
                        .OrderBy(u => u.SponsorFloor)
                        .ThenByDescending(u => u.DateCreate)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var downlineResponses = downlines.Select(d => MapToDownlineResponse(d, user, db)).ToList();

                    var response = new DownlineListResponse
                    {
                        Downlines = downlineResponses,
                        TotalCount = totalCount,
                        CurrentPage = page,
                        PageSize = pageSize,
                        TotalPages = totalPages
                    };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách downline thành công",
                    Result = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET DOWNLINE TREE - Lấy cây downline
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy cây downline có cấu trúc phân cấp
        /// </summary>
        [HttpGet("GetDownlineTree")]
        public IActionResult GetDownlineTree(
            [FromHeader] string Authorization,
            [FromQuery] int maxLevel = 3)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new DefaultResponse { Status = false, Message = "Token không được để trống." });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return Unauthorized(new DefaultResponse { Status = false, Message = userInfo.Message });

                var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userInfo.Result.Id);
                    if (user == null)
                        return NotFound(new DefaultResponse { Status = false, Message = "Không tìm thấy user." });

                    // Get all downlines up to maxLevel
                    var maxFloor = user.SponsorFloor + maxLevel;
                    var allDownlines = db.AspNetUsers
                        .Where(u => u.SponsorNode.StartsWith(user.SponsorNode) && 
                                   u.Id != user.Id &&
                                   u.SponsorFloor <= maxFloor)
                        .ToList();

                    // Get direct children (F1)
                    var directChildren = allDownlines
                        .Where(u => u.SponsorId == user.Id)
                        .OrderByDescending(u => u.DateCreate)
                        .Select(u => MapToDownlineResponse(u, user, db))
                        .ToList();

                    // Build tree recursively
                    foreach (var child in directChildren)
                    {
                        BuildDownlineTree(child, allDownlines, user, db, maxLevel);
                    }

                    var response = new
                    {
                        RootUser = new
                        {
                            UserId = user.Id,
                            UserName = user.UserName,
                            FullName = user.FullName,
                            ReferralCode = user.ReferralCode
                        },
                        Children = directChildren,
                        TotalCount = allDownlines.Count
                    };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy cây downline thành công",
                    Result = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET DIRECT REFERRALS - Lấy F1 trực tiếp
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy danh sách F1 trực tiếp (direct referrals)
        /// </summary>
        [HttpGet("GetDirectReferrals")]
        public IActionResult GetDirectReferrals(
            [FromHeader] string Authorization,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new DefaultResponse { Status = false, Message = "Token không được để trống." });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return Unauthorized(new DefaultResponse { Status = false, Message = userInfo.Message });

                var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userInfo.Result.Id);
                    if (user == null)
                        return NotFound(new DefaultResponse { Status = false, Message = "Không tìm thấy user." });

                    var query = db.AspNetUsers.Where(u => u.SponsorId == user.Id);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                    var f1Members = query
                        .OrderByDescending(u => u.DateCreate)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var f1Responses = f1Members.Select(d => MapToDownlineResponse(d, user, db)).ToList();

                    var response = new DownlineListResponse
                    {
                        Downlines = f1Responses,
                        TotalCount = totalCount,
                        CurrentPage = page,
                        PageSize = pageSize,
                        TotalPages = totalPages
                    };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy danh sách F1 thành công",
                    Result = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET COMMISSION STATS - Thống kê hoa hồng
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy thống kê hoa hồng chi tiết
        /// </summary>
        [HttpGet("GetCommissionStats")]
        public IActionResult GetCommissionStats([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new DefaultResponse { Status = false, Message = "Token không được để trống." });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return Unauthorized(new DefaultResponse { Status = false, Message = userInfo.Message });

                var commissions = db.UserTransactions
                    .Where(t => t.UserId == userInfo.Result.Id && 
                                   t.CommissionType.HasValue && 
                                   t.Status == true)
                        .ToList();

                    var now = DateTime.Now;
                    var today = now.Date;
                    var firstDayOfWeek = today.AddDays(-(int)today.DayOfWeek);
                    var firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
                    var firstDayOfYear = new DateTime(now.Year, 1, 1);

                    var response = new CommissionStatsResponse
                    {
                        TotalEarned = commissions.Sum(t => t.Amount ?? 0),
                        TodayEarned = commissions.Where(t => t.DateCreate >= today).Sum(t => t.Amount ?? 0),
                        WeekEarned = commissions.Where(t => t.DateCreate >= firstDayOfWeek).Sum(t => t.Amount ?? 0),
                        MonthEarned = commissions.Where(t => t.DateCreate >= firstDayOfMonth).Sum(t => t.Amount ?? 0),
                        YearEarned = commissions.Where(t => t.DateCreate >= firstDayOfYear).Sum(t => t.Amount ?? 0),
                        
                        // Theo loại (giả sử CommissionType: 1=Direct, 2=Indirect, 3=Bonus)
                        DirectCommission = commissions.Where(t => t.CommissionType == 1).Sum(t => t.Amount ?? 0),
                        IndirectCommission = commissions.Where(t => t.CommissionType == 2).Sum(t => t.Amount ?? 0),
                        BonusCommission = commissions.Where(t => t.CommissionType == 3).Sum(t => t.Amount ?? 0),
                        
                        // TODO: Phân theo nguồn cần có thêm field trong DB
                        FromInstallment = 0,
                        FromWholesale = 0,
                        FromPoints = 0
                    };

                    // Monthly chart (12 tháng gần nhất)
                    for (int i = 11; i >= 0; i--)
                    {
                        var monthDate = now.AddMonths(-i);
                        var monthStart = new DateTime(monthDate.Year, monthDate.Month, 1);
                        var monthEnd = monthStart.AddMonths(1);

                        var monthAmount = commissions
                            .Where(t => t.DateCreate >= monthStart && t.DateCreate < monthEnd)
                            .Sum(t => t.Amount ?? 0);

                        response.MonthlyChart.Add(new CommissionByMonth
                        {
                            Month = monthDate.Month,
                            Year = monthDate.Year,
                            MonthText = monthDate.ToString("MM/yyyy"),
                            Amount = monthAmount
                        });
                    }

                    // Level chart
                    var levelGroups = commissions.GroupBy(t => t.CommissionType ?? 0);
                    foreach (var group in levelGroups)
                    {
                        response.LevelChart.Add(new CommissionByLevel
                        {
                            Level = group.Key,
                            LevelText = GetCommissionTypeText(group.Key),
                            Amount = group.Sum(t => t.Amount ?? 0),
                            TransactionCount = group.Count()
                        });
                    }

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy thống kê hoa hồng thành công",
                    Result = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET COMMISSION HISTORY - Lịch sử hoa hồng
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy lịch sử hoa hồng chi tiết
        /// </summary>
        [HttpGet("GetCommissionHistory")]
        public IActionResult GetCommissionHistory(
            [FromHeader] string Authorization,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new DefaultResponse { Status = false, Message = "Token không được để trống." });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return Unauthorized(new DefaultResponse { Status = false, Message = userInfo.Message });

                var query = db.UserTransactions
                    .Where(t => t.UserId == userInfo.Result.Id && t.CommissionType.HasValue);

                    var totalCount = query.Count();
                    var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                    var transactions = query
                        .OrderByDescending(t => t.DateCreate)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var commissionTransactions = new List<CommissionTransaction>();

                    foreach (var trans in transactions)
                    {
                        var fromUser = db.AspNetUsers.FirstOrDefault(u => u.Id == trans.UserIdIncurred);
                        var currentUser = db.AspNetUsers.FirstOrDefault(u => u.Id == userInfo.Result.Id);

                        // Calculate level difference
                        var level = 0;
                        if (fromUser != null && currentUser != null)
                        {
                            level = (fromUser.SponsorFloor ?? 0) - (currentUser.SponsorFloor ?? 0);
                        }

                        commissionTransactions.Add(new CommissionTransaction
                        {
                            TransactionId = trans.Id,
                            FromUserId = trans.UserIdIncurred,
                            FromUserName = fromUser?.UserName ?? "N/A",
                            FromFullName = fromUser?.FullName ?? "N/A",
                            Level = level,
                            LevelText = level > 0 ? $"F{level}" : "N/A",
                            Amount = trans.Amount ?? 0,
                            CommissionTypeText = GetCommissionTypeText(trans.CommissionType ?? 0),
                            Description = $"Hoa hồng từ {fromUser?.FullName ?? "N/A"}",
                            CreatedDate = trans.DateCreate ?? DateTime.Now,
                            IsConfirmed = trans.IsConfirm ?? false
                        });
                    }

                    var response = new CommissionHistoryResponse
                    {
                        Transactions = commissionTransactions,
                        TotalCount = totalCount,
                        CurrentPage = page,
                        PageSize = pageSize,
                        TotalPages = totalPages
                    };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy lịch sử hoa hồng thành công",
                    Result = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // GET REFERRAL LINK - Lấy link giới thiệu
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Lấy link giới thiệu của user
        /// </summary>
        [HttpGet("GetReferralLink")]
        public IActionResult GetReferralLink([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new DefaultResponse { Status = false, Message = "Token không được để trống." });

                var token = Authorization.Replace("Bearer ", "");
                using var db = !HttpContext.IsLocal() ? DataEntities.Create(Request.Host.Host, Enum_Database.Main, false, false) : new DataEntities();
                var userInfo = C_User.GetUserByToken(db, token);

                if (!userInfo.Status)
                    return Unauthorized(new DefaultResponse { Status = false, Message = userInfo.Message });

                var user = db.AspNetUsers.FirstOrDefault(u => u.Id == userInfo.Result.Id);
                    if (user == null)
                        return NotFound(new DefaultResponse { Status = false, Message = "Không tìm thấy user." });

                    var response = new
                    {
                        ReferralCode = user.ReferralCode,
                        ReferralLink = $"{C_Config.Domain}/register?ref={user.ReferralCode}",
                        ShortLink = $"{C_Config.Domain}/r/{user.ReferralCode}",
                        QRCodeUrl = $"{C_Config.Domain}/qr/{user.ReferralCode}"
                    };

                return Ok(new DefaultResponse
                {
                    Status = true,
                    Message = "Lấy link giới thiệu thành công",
                    Result = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new DefaultResponse { Status = false, Message = $"Lỗi: {ex.Message}" });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Map entity sang DownlineResponse
        /// </summary>
        private DownlineResponse MapToDownlineResponse(AspNetUsers downline, AspNetUsers currentUser, DataEntities db)
        {
            // Calculate level (F1, F2, F3...)
            var level = (downline.SponsorFloor ?? 0) - (currentUser.SponsorFloor ?? 0);

            // Count direct referrals of this downline
            var directReferrals = db.AspNetUsers.Count(u => u.SponsorId == downline.Id);

            // Count total team of this downline
            var totalTeam = db.AspNetUsers.Count(u => 
                u.SponsorNode.StartsWith(downline.SponsorNode) && 
                u.Id != downline.Id);

            // Calculate total purchase (from Invoices)
            var totalPurchase = db.Invoices
                .Where(i => i.UserId == downline.Id && i.PaymentStatus == "Paid")
                .Sum(i => (decimal?)i.TotalAmount) ?? 0;

            // Calculate commission generated for current user
            var commissionGenerated = db.UserTransactions
                .Where(t => t.UserId == currentUser.Id && 
                           t.UserIdIncurred == downline.Id && 
                           t.CommissionType.HasValue &&
                           t.Status == true)
                .Sum(t => (decimal?)t.Amount) ?? 0;

            // Get last activity (last login or last transaction)
            var lastLogin = db.UserLoginHistory
                .Where(h => h.UserId == downline.Id)
                .OrderByDescending(h => h.LoginDate)
                .FirstOrDefault();

            return new DownlineResponse
            {
                UserId = downline.Id,
                UserName = downline.UserName,
                FullName = downline.FullName,
                Email = downline.Email,
                PhoneNumber = downline.PhoneNumber,
                ReferralCode = downline.ReferralCode,
                SponsorNode = downline.SponsorNode,
                SponsorFloor = downline.SponsorFloor ?? 0,
                Level = level,
                RelationshipText = level > 0 ? $"F{level}" : "Self",
                DirectReferrals = directReferrals,
                TotalTeamMembers = totalTeam,
                TotalPurchase = totalPurchase,
                CommissionGenerated = commissionGenerated,
                IsActive = downline.IsActive,
                JoinDate = downline.DateCreate,
                LastActivityDate = lastLogin?.LoginDate
            };
        }

        /// <summary>
        /// Build downline tree recursively
        /// </summary>
        private void BuildDownlineTree(
            DownlineResponse parent, 
            List<AspNetUsers> allDownlines,
            AspNetUsers rootUser,
            DataEntities db,
            int maxLevel)
        {
            var currentLevel = parent.Level;
            if (currentLevel >= maxLevel)
                return;

            // Find direct children
            var children = allDownlines
                .Where(u => u.SponsorId == parent.UserId)
                .OrderByDescending(u => u.DateCreate)
                .ToList();

            foreach (var child in children)
            {
                var childResponse = MapToDownlineResponse(child, rootUser, db);
                parent.Children.Add(childResponse);

                // Recursive call
                BuildDownlineTree(childResponse, allDownlines, rootUser, db, maxLevel);
            }
        }

        /// <summary>
        /// Get commission type text
        /// </summary>
        private string GetCommissionTypeText(int type)
        {
            return type switch
            {
                1 => "Hoa hồng trực tiếp (F1)",
                2 => "Hoa hồng gián tiếp (F2+)",
                3 => "Thưởng đặc biệt",
                _ => "Khác"
            };
        }
    }
}

