using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Models;

namespace PszichoProjekt.Application.Abstractions;

public interface IStatisticsService
{
    PeriodStatisticsReport GeneratePeriodReport(DateOnly fromDate, DateOnly toDate);
}
