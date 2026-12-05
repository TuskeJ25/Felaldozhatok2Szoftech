using System;
using System.Collections.Generic;
using System.Text;

namespace PszichoProjekt.Application.Abstractions
{
    public interface IClock
    {
        DateTime Now { get; }
    }
}
