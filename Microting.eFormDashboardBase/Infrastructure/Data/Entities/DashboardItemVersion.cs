// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormApi.BasePn.Infrastructure.Database.Base;
using Microting.eFormDashboardBase.Infrastructure.Enums;

namespace Microting.eFormDashboardBase.Infrastructure.Data.Entities
{
    public class DashboardItemVersion : BaseEntity
    {
        public int FieldId { get; set; }
        public int? FilterFieldId { get; set; }
        public int? FilterFieldOptionId { get; set; }
        public DashboardPeriodUnits Period { get; set; }
        public DashboardChartTypes ChartType { get; set; }
        public bool CompareEnabled { get; set; }
        public bool CalculateAverage { get; set; }
        public int Position { get; set; }
        public int DashboardItemId { get; set; }
        public virtual DashboardItem DashboardItem { get; set; }
    }
}