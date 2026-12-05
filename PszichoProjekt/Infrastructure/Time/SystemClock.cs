using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Abstractions;

namespace PszichoProjekt.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
}
