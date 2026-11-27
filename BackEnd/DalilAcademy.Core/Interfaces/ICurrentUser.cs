using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Interfaces
{
    public interface ICurrentUser
    {
        int? Id { get; }
        string? Role { get; }
        bool IsAuthenticated { get; }
    }
}
