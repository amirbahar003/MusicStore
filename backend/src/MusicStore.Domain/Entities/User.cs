    using MusicStore.Domain.Common;
    using MusicStore.Domain.Enums;

    namespace MusicStore.Domain.Entities
    {
        public class User:BaseEntity
        {
            public string FirstName { get; set; } = string.Empty;

            public string LastName { get; set; } = string.Empty;

            public string MobileNumber { get; set; } = string.Empty;

            public string Email { get; set; } = string.Empty;

            public string PasswordHash { get; set; } = string.Empty;

            public UserRole Role { get; set; } = UserRole.Student;

            public bool IsActive { get; set; } = true;

            public bool IsMobileVerified { get; set; } = false;
        }
    }
