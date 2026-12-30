// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure.Constants;
using Microting.eFormApi.BasePn.Infrastructure.Database.Base;

namespace Microting.eFormDashboardBase.Infrastructure.Data.Entities
{
    public class DashboardItemCompare : BaseEntity
    {
        public int? LocationId { get; set; }
        public int? TagId { get; set; }
        public int Position { get; set; }
        public int DashboardItemId { get; set; }
        public virtual DashboardItem DashboardItem { get; set; }

        public async Task Create(eFormDashboardPnDbContext dbContext)
        {
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            Version = 1;
            WorkflowState = Constants.WorkflowStates.Created;

            await dbContext.DashboardItemCompares.AddAsync(this).ConfigureAwait(false);
            await dbContext.SaveChangesAsync().ConfigureAwait(false);

            await dbContext.DashboardItemCompareVersions.AddAsync(MapVersion(this)).ConfigureAwait(false);
            await dbContext.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task Update(eFormDashboardPnDbContext dbContext)
        {
            var dashboardItemCompare = await dbContext.DashboardItemCompares
                .FirstOrDefaultAsync(x => x.Id == Id).ConfigureAwait(false);

            if (dashboardItemCompare == null)
            {
                throw new NullReferenceException($"Could not find dashboardItemCompare with id: {Id}");
            }

            dashboardItemCompare.DashboardItemId = DashboardItemId;
            dashboardItemCompare.LocationId = LocationId;
            dashboardItemCompare.Position = Position;
            dashboardItemCompare.TagId = TagId;

            if (dbContext.ChangeTracker.HasChanges())
            {
                dashboardItemCompare.UpdatedAt = DateTime.UtcNow;
                dashboardItemCompare.Version += 1;

                await dbContext.DashboardItemCompareVersions.AddAsync(MapVersion(dashboardItemCompare)).ConfigureAwait(false);
                await dbContext.SaveChangesAsync().ConfigureAwait(false);
            }
        }

        public async Task Delete(eFormDashboardPnDbContext dbContext)
        {
            var dashboardItemCompare = await dbContext.DashboardItemCompares
                .FirstOrDefaultAsync(x => x.Id == Id).ConfigureAwait(false);

            if (dashboardItemCompare == null)
            {
                throw new NullReferenceException($"Could not find dashboardItemCompare with id: {Id}");
            }

            dashboardItemCompare.WorkflowState = Constants.WorkflowStates.Removed;

            if (dbContext.ChangeTracker.HasChanges())
            {
                dashboardItemCompare.UpdatedAt = DateTime.UtcNow;
                dashboardItemCompare.Version += 1;

                await dbContext.DashboardItemCompareVersions.AddAsync(MapVersion(dashboardItemCompare)).ConfigureAwait(false);
                await dbContext.SaveChangesAsync().ConfigureAwait(false);
            }
        }

        private static DashboardItemCompareVersion MapVersion(DashboardItemCompare dashboardItemCompare)
        {
            return new DashboardItemCompareVersion()
            {
                DashboardItemId = dashboardItemCompare.DashboardItemId,
                DashboardItemCompareId = dashboardItemCompare.Id,
                CreatedAt = dashboardItemCompare.CreatedAt,
                UpdatedAt = dashboardItemCompare.UpdatedAt,
                CreatedByUserId = dashboardItemCompare.CreatedByUserId,
                UpdatedByUserId = dashboardItemCompare.UpdatedByUserId,
                Version = dashboardItemCompare.Version,
                LocationId = dashboardItemCompare.LocationId,
                Position = dashboardItemCompare.Position,
                TagId = dashboardItemCompare.TagId
            };
        }
    }
}