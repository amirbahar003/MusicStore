
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using MusicStore.Application.DTOS.Auth;
using MusicStore.Application.Exrensions;
using MusicStore.Application.Interface.Auth.Repositories;
using MusicStore.Application.Interface.Auth.Services;
using MusicStore.Application.Interface.Users.Repository;
using MusicStore.Domain.Entities;
using MusicStore.Domain.Enums;

namespace MusicStore.Application.Services.AuthServices
{
    public class AuthService : IAuthServices
    {
        private readonly IOtpRepository _otpRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly IConfiguration _configuration;
        private readonly IJwtService _jwtService;
        private readonly ISmsService _smsService;

        public AuthService(
            IOtpRepository otpRepository,
            IUserRepository userRepository,
            IPasswordHasherService passwordHasher,
            IConfiguration configuration,
            IJwtService jwtService,
            ISmsService smsService)
        {
            _otpRepository = otpRepository;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
            _jwtService = jwtService;
            _smsService = smsService;
        }

        // تولید کد OTP شش رقمی
        private string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        }

        // هش کردن OTP با HMAC-SHA256
        private string HashOtp(string code)
        {
            var secretKey = _configuration["OtpSettings:SecretKey"];

            if (string.IsNullOrWhiteSpace(secretKey))
                throw new InvalidOperationException("OTP secret key is not configured.");

            using var hmac = new HMACSHA256(
                Encoding.UTF8.GetBytes(secretKey));

            var hash = hmac.ComputeHash(
                Encoding.UTF8.GetBytes(code));

            return Convert.ToBase64String(hash);
        }

        // مقایسه امن دو هش
        private bool AreHashesEqual(string firstHash, string secondHash)
        {
            if (string.IsNullOrWhiteSpace(firstHash) ||
                string.IsNullOrWhiteSpace(secondHash))
                return false;

            try
            {
                var firstBytes = Convert.FromBase64String(firstHash);
                var secondBytes = Convert.FromBase64String(secondHash);

                return CryptographicOperations.FixedTimeEquals(
                    firstBytes,
                    secondBytes);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // هش کردن VerificationToken
        private string HashVerificationToken(string token)
        {
            using var sha256 = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }

        // تولید VerificationToken تصادفی
        private string GenerateVerificationToken()
        {
            var tokenBytes = RandomNumberGenerator.GetBytes(32);

            return Convert.ToBase64String(tokenBytes);
        }

        // اعتبارسنجی و نرمال‌سازی شماره موبایل
        private string NormalizeMobileNumber(string mobileNumber)
        {
            mobileNumber = mobileNumber.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                mobileNumber,
                @"^09\d{9}$"))
            {
                throw new ArgumentException("Invalid mobile number.");
            }

            return mobileNumber;
        }

        // تکمیل ثبت نام
        public async Task<string> CompleteRegistrationAsync(
            CompleteRegistrationDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.VerificationToken))
                throw new ArgumentException("Verification token is required.");

            // هش کردن توکن دریافتی
            var tokenHash = HashVerificationToken(dto.VerificationToken);

            // پیدا کردن OTP مربوط به توکن
            var otpCode = await _otpRepository.GetByVerificationTokenHashAsync(tokenHash,OtpPurpose.Registration);
            if (otpCode == null)
                throw new UnauthorizedAccessException("Invalid verification token.");

            // بررسی مصرف شدن OTP
            if (!otpCode.IsUsed)
                throw new UnauthorizedAccessException("OTP has not been verified.");

            // بررسی انقضای VerificationToken
            if (otpCode.VerificationTokenExpiresAt == null ||
                otpCode.VerificationTokenExpiresAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException(
                    "Verification token has expired.");
            }

            // بررسی نام
            if (string.IsNullOrWhiteSpace(dto.FirstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                throw new ArgumentException("Last name is required.");

            // بررسی ایمیل
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email is required.");

            var email = dto.Email.Trim().ToLowerInvariant();

            if (!System.Net.Mail.MailAddress.TryCreate(email, out _))
                throw new ArgumentException("Invalid email address.");

            // بررسی رمز عبور
            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Password is required.");

            if (dto.Password.Length < 8)
                throw new ArgumentException(
                    "Password must be at least 8 characters long.");

            // بررسی تکراری نبودن شماره موبایل
            var existingUserByMobile =
                await _userRepository.GetByMobileNumberAsync(
                    otpCode.MobileNumber);

            if (existingUserByMobile != null)
                throw new ConflictException(
                    "This mobile number is already registered.");

            // بررسی تکراری نبودن ایمیل
            var existingUserByEmail =
                await _userRepository.GetByEmailAsync(email);

            if (existingUserByEmail != null)
                throw new ConflictException(
                    "This email is already registered.");

            // ساخت کاربر جدید
            var user = new User
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                MobileNumber = otpCode.MobileNumber,
                Email = email,
                PasswordHash = _passwordHasher.HashPassword(dto.Password),
                Role = UserRole.Student,
                IsActive = true,
                IsMobileVerified = true,
                CreatedAt = DateTime.UtcNow
            };

            // ذخیره کاربر
            await _userRepository.AddAsync(user);

            // غیرقابل استفاده کردن VerificationToken
            otpCode.VerificationTokenHash = null;
            otpCode.VerificationTokenExpiresAt = null;

            await _otpRepository.UpdateAsync(otpCode);

            // تولید JWT
            var jwtToken = _jwtService.GenerateToken(user);

            return jwtToken;
        }

        // ورود کاربر
        public async Task<string> LoginAsync(LoginDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            // بررسی شماره موبایل
            if (string.IsNullOrWhiteSpace(dto.MobileNumber))
                throw new ArgumentException("Mobile number is required.");

            // بررسی رمز عبور
            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Password is required.");

            // نرمال‌سازی شماره موبایل
            var mobileNumber = NormalizeMobileNumber(dto.MobileNumber);

            // پیدا کردن کاربر
            var user = await _userRepository
                .GetByMobileNumberAsync(mobileNumber);

            if (user == null)
                throw new UnauthorizedAccessException(
                    "Invalid mobile number or password.");

            // بررسی رمز عبور
            var isPasswordValid = _passwordHasher.VerifyPassword(
                user.PasswordHash,
                dto.Password);

            if (!isPasswordValid)
                throw new UnauthorizedAccessException(
                    "Invalid mobile number or password.");

            // بررسی فعال بودن حساب
            if (!user.IsActive)
                throw new UnauthorizedAccessException(
                    "Your account is inactive.");

            // تولید JWT
            var token = _jwtService.GenerateToken(user);

            return token;
        }

        // درخواست OTP
        public async Task RequestOtpAsync(RequestOtpDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.MobileNumber))
                throw new ArgumentException("Mobile number is required.");

            dto.MobileNumber = NormalizeMobileNumber(dto.MobileNumber);

            // تولید و هش کردن OTP
            var code = GenerateOtp();
            var codeHash = HashOtp(code);

            // غیرفعال کردن OTP قبلی
            var existingOtp = await _otpRepository.GetLatestByMobileNumberAsync(dto.MobileNumber,OtpPurpose.Registration);

            if (existingOtp != null)
            {
                existingOtp.IsUsed = true;
                existingOtp.VerificationTokenHash = null;
                existingOtp.VerificationTokenExpiresAt = null;

                await _otpRepository.UpdateAsync(existingOtp);
            }

            // ساخت OTP جدید
            var otpCode = new OtpCode
            {
                MobileNumber = dto.MobileNumber,
                CodeHash = codeHash,
                Purpose = OtpPurpose.Registration,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            // ذخیره در دیتابیس
            await _otpRepository.AddAsync(otpCode);

            // ارسال پیامک
            await _smsService.SendOtpAsync(dto.MobileNumber, code);
        }

        // تأیید OTP
        public async Task<string> VerifyOtpAsync(VerifyOtpDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.MobileNumber))
                throw new ArgumentException("Mobile number is required.");

            dto.MobileNumber = NormalizeMobileNumber(dto.MobileNumber);

            if (string.IsNullOrWhiteSpace(dto.Code))
                throw new ArgumentException("OTP code is required.");

            // بررسی شش رقمی بودن کد
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                dto.Code,
                @"^\d{6}$"))
            {
                throw new ArgumentException("Invalid OTP code.");
            }

            // دریافت آخرین OTP
            var otpCode = await _otpRepository.GetLatestByMobileNumberAsync(dto.MobileNumber,OtpPurpose.Registration);

            if (otpCode == null)
                throw new NotFoundException("OTP code not found.");

            // بررسی انقضا
            if (otpCode.ExpiresAt <= DateTime.UtcNow)
                throw new ArgumentException("OTP code has expired.");

            // بررسی استفاده قبلی
            if (otpCode.IsUsed)
                throw new ArgumentException("OTP code has already been used.");

            // هش کردن کد واردشده
            var inputCodeHash = HashOtp(dto.Code);

            // مقایسه امن هش‌ها
            if (!AreHashesEqual(inputCodeHash, otpCode.CodeHash))
                throw new ArgumentException("Invalid OTP code.");

            // مصرف OTP
            otpCode.IsUsed = true;

            // تولید VerificationToken
            var verificationToken = GenerateVerificationToken();

            // ذخیره هش توکن
            otpCode.VerificationTokenHash =
                HashVerificationToken(verificationToken);

            otpCode.VerificationTokenExpiresAt =
                DateTime.UtcNow.AddMinutes(10);

            await _otpRepository.UpdateAsync(otpCode);

            return verificationToken;
        }

        // دریافت اطلاعات کاربر فعلی
        public async Task<User?> GetCurrentUserAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            return await _userRepository.GetByIdAsync(userId);
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.MobileNumber))
                throw new ArgumentException("Mobile number is required.");

            var mobileNumber = NormalizeMobileNumber(dto.MobileNumber);

            // بررسی وجود کاربر
            var user = await _userRepository.GetByMobileNumberAsync(mobileNumber);

            // برای جلوگیری از شناسایی شماره‌های ثبت‌نام‌شده،
            // در هر دو حالت پاسخ یکسان می‌دهیم.
            if (user == null)
                return;

            // تولید OTP
            var code = GenerateOtp();
            var codeHash = HashOtp(code);

            // غیرفعال کردن OTP قبلی مخصوص بازیابی رمز
            var existingOtp = await _otpRepository.GetLatestByMobileNumberAsync(
                mobileNumber,
                OtpPurpose.PasswordReset);

            if (existingOtp != null)
            {
                existingOtp.IsUsed = true;
                existingOtp.VerificationTokenHash = null;
                existingOtp.VerificationTokenExpiresAt = null;

                await _otpRepository.UpdateAsync(existingOtp);
            }

            // ساخت OTP جدید
            var otpCode = new OtpCode
            {
                MobileNumber = mobileNumber,
                CodeHash = codeHash,
                Purpose = OtpPurpose.PasswordReset,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _otpRepository.AddAsync(otpCode);

            // ارسال پیامک
            await _smsService.SendOtpAsync(mobileNumber, code);
        }
        public async Task<string> VerifyForgotPasswordAsync(
            VerifyForgotPasswordDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.MobileNumber))
                throw new ArgumentException("Mobile number is required.");

            var mobileNumber = NormalizeMobileNumber(dto.MobileNumber);

            if (string.IsNullOrWhiteSpace(dto.Code))
                throw new ArgumentException("OTP code is required.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                dto.Code,
                @"^\d{6}$"))
            {
                throw new ArgumentException("Invalid OTP code.");
            }

            // دریافت آخرین OTP مخصوص بازیابی رمز
            var otpCode = await _otpRepository.GetLatestByMobileNumberAsync(
                mobileNumber,
                OtpPurpose.PasswordReset);

            if (otpCode == null)
                throw new NotFoundException("OTP code not found.");

            if (otpCode.ExpiresAt <= DateTime.UtcNow)
                throw new ArgumentException("OTP code has expired.");

            if (otpCode.IsUsed)
                throw new ArgumentException("OTP code has already been used.");

            var user = await _userRepository.GetByMobileNumberAsync(mobileNumber);

            if (user == null || !user.IsActive)
                throw new UnauthorizedAccessException("Account is unavailable.");

            // بررسی هش کد
            var inputCodeHash = HashOtp(dto.Code);

            if (!AreHashesEqual(inputCodeHash, otpCode.CodeHash))
                throw new ArgumentException("Invalid OTP code.");

            // مصرف OTP
            otpCode.IsUsed = true;

            // تولید توکن اختصاصی بازیابی رمز
            var resetToken = GenerateVerificationToken();

            otpCode.VerificationTokenHash = HashVerificationToken(resetToken);

            otpCode.VerificationTokenExpiresAt =
                DateTime.UtcNow.AddMinutes(10);

            await _otpRepository.UpdateAsync(otpCode);

            return resetToken;
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.ResetToken))
                throw new ArgumentException("Reset token is required.");

            if (string.IsNullOrWhiteSpace(dto.NewPassword))
                throw new ArgumentException("New password is required.");

            if (dto.NewPassword.Length < 8)
                throw new ArgumentException(
                    "Password must be at least 8 characters long.");

            // هش کردن ResetToken
            var tokenHash = HashVerificationToken(dto.ResetToken);

            // پیدا کردن OTP مخصوص بازیابی رمز
            var otpCode = await _otpRepository.GetByVerificationTokenHashAsync(
                tokenHash,
                OtpPurpose.PasswordReset);

            if (otpCode == null)
                throw new UnauthorizedAccessException("Invalid reset token.");

            // بررسی اعتبار توکن
            if (!otpCode.IsUsed ||
                otpCode.VerificationTokenExpiresAt == null ||
                otpCode.VerificationTokenExpiresAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException(
                    "Reset token has expired or is invalid.");
            }

            // پیدا کردن کاربر
            var user = await _userRepository.GetByMobileNumberAsync(
                otpCode.MobileNumber);

            if (user == null)
                throw new NotFoundException("User not found.");

            if (!user.IsActive)
                throw new UnauthorizedAccessException("Account is inactive.");

            // هش کردن رمز جدید
            user.PasswordHash = _passwordHasher.HashPassword(dto.NewPassword);

            // ذخیره تغییرات کاربر
            await _userRepository.UpdateAsync(user);

            // غیرقابل استفاده کردن ResetToken
            otpCode.VerificationTokenHash = null;
            otpCode.VerificationTokenExpiresAt = null;

            await _otpRepository.UpdateAsync(otpCode);
        }
    }
}
