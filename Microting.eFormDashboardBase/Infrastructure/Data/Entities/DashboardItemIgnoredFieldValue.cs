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
    public class DashboardItemIgnoredFieldValue : BaseEntity
    {
        public int FieldOptionId { get; set; }
        public string FieldValue { get; set; }
        public int DashboardItemId { get; set; }
        public virtual DashboardItem DashboardItem { get; set; }

        public async Task Create(eFormDashboardPnDbContext dbContext)
        {
            WorkflowState = Constants.WorkflowStates.Created;
            Version = 1;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;

            await dbContext.DashboardItemIgnoredFieldValues.AddAsync(this);
            await dbContext.SaveChangesAsync().ConfigureAwait(false);

            await dbContext.DashboardItemIgnoredFieldValueVersions.AddAsync(MapVersion(this));
            await dbContext.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task Update(eFormDashboardPnDbContext dbContext)
        {
            var dashboardItemIgnoredFieldValue = await dbContext.DashboardItemIgnoredFieldValues
                .FirstOrDefaultAsync(x => x.Id == Id);

            if (dashboardItemIgnoredFieldValue == null)
            {
                throw new NullReferenceException($"Could not find ignoredAnswer with id: {Id}");
            }

            dashboardItemIgnoredFieldValue.FieldOptionId = FieldOptionId;
            dashboardItemIgnoredFieldValue.FieldValue = FieldValue;
            dashboardItemIgnoredFieldValue.DashboardItemId = DashboardItemId;

            if (dbContext.ChangeTracker.HasChanges())
            {
                dashboardItemIgnoredFieldValue.UpdatedAt = DateTime.UtcNow;
                dashboardItemIgnoredFieldValue.Version += 1;

                await dbContext.DashboardItemIgnoredFieldValueVersions.AddAsync(MapVersion(dashboardItemIgnoredFieldValue)).ConfigureAwait(false);
                await dbContext.SaveChangesAsync().ConfigureAwait(false);
            }
        }

        public async Task Delete(eFormDashboardPnDbContext dbContext)
        {
            var dashboardItemIgnoredFieldValue = await dbContext.DashboardItemIgnoredFieldValues
                .FirstOrDefaultAsync(x => x.Id == Id);

            if (dashboardItemIgnoredFieldValue == null)
            {
                throw new NullReferenceException($"Could not find ignoredAnswer with id: {Id}");
            }

            dashboardItemIgnoredFieldValue.WorkflowState = Constants.WorkflowStates.Removed;

            if (dbContext.ChangeTracker.HasChanges())
            {
                dashboardItemIgnoredFieldValue.UpdatedAt = DateTime.UtcNow;
                dashboardItemIgnoredFieldValue.Version += 1;

                await dbContext.DashboardItemIgnoredFieldValueVersions.AddAsync(MapVersion(dashboardItemIgnoredFieldValue)).ConfigureAwait(false);
                await dbContext.SaveChangesAsync().ConfigureAwait(false);
            }
        }

        private static DashboardItemIgnoredFieldValueVersion MapVersion(DashboardItemIgnoredFieldValue dashboardItemIgnoredFieldValue)
        {
            return new DashboardItemIgnoredFieldValueVersion()
            {
                DashboardItemId = dashboardItemIgnoredFieldValue.DashboardItemId,
                CreatedAt = dashboardItemIgnoredFieldValue.CreatedAt,
                UpdatedAt = dashboardItemIgnoredFieldValue.UpdatedAt,
                Version = dashboardItemIgnoredFieldValue.Version,
                WorkflowState = dashboardItemIgnoredFieldValue.WorkflowState,
                UpdatedByUserId = dashboardItemIgnoredFieldValue.UpdatedByUserId,
                CreatedByUserId = dashboardItemIgnoredFieldValue.CreatedByUserId,
                FieldOptionId = dashboardItemIgnoredFieldValue.FieldOptionId,
                FieldValue = dashboardItemIgnoredFieldValue.FieldValue,
                DashboardItemIgnoredFieldValueId = dashboardItemIgnoredFieldValue.Id
            };
        }
    }
}