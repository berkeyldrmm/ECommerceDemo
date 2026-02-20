using ECommerceDemo.Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceDemo.Persistence.Pagination
{
    public static class PaginationExtension
    {
        public async static Task<PagedListDto<T>> PagedListResponse<T>(this IQueryable<T> source, int pageSize, int pageNumber, CancellationToken cancellationToken)
        {
            IEnumerable<T> datas = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            int totalDatas = source.Count();

            return new(totalDatas, pageNumber, pageSize, datas);
        }
    }
}
