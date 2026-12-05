using System;
using System.Collections.Generic;
using System.Text;

namespace PszichoProjekt.Infrastructure.Json;

public sealed class DataValidationException : Exception
{
    public DataValidationException(string message) : base(message)
    {
    }

    public DataValidationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
