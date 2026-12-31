using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebUntis.Application.Commands;
using WebUntis.Domain.Entities;
using WebUntis.Domain.Exceptions;
using WebUntis.Infrastructure.Protocol.Dtos;
using WebUntis.Infrastructure.Protocol.Mappers;

namespace WebUntis.Application.Client
{
    public sealed partial class WebUntisClient
    {
        /// <inheritdoc/>
        public async Task<List<ClassregCategory>> GetClassregCategoriesAsync(CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<EmptyParamsCommand, List<ClassregCategoryDto>>(
                    "Client requested classreg categories", "getClassregCategories",
                    new EmptyParamsCommand(), requiresSession: true, ct);

                return MapList("getClassregCategories", dtos, ClassregCategoryMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<ClassregCategory>>(ex);
            }
        }

        /// <inheritdoc/>
        public async Task<List<ClassregCategoryGroup>> GetClassregCategoryGroupsAsync(CancellationToken ct = default)
        {
            try
            {
                var dtos = await ExecuteAsync<EmptyParamsCommand, List<ClassregCategoryGroupDto>>(
                    "Client requested classreg category groups", "getClassregCategoryGroups",
                    new EmptyParamsCommand(), requiresSession: true, ct);

                return MapList("getClassregCategoryGroups", dtos, ClassregCategoryGroupMapper.Map);
            }
            catch (Exception ex) when (CanHandle(ex))
            {
                return HandleError<List<ClassregCategoryGroup>>(ex);
            }
        }
    }
}
