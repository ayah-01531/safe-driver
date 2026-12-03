using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Exceptions
{
    public class NotFoundException(string message) : Exception(message);
    public class ConflictException(string message) : Exception(message);
    public class UnauthorizedException(string message) : Exception(message);
    public class InvalidFileException(string message) : Exception(message);

    public class BadRequestException(string message) : Exception(message);


    public class ProfilePhotoUpdateException(string message, Exception innerException)
        : Exception(message, innerException);

}
