using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Extensions
{
    public static class LinqExtensions
    {
        public static PaginatedResultDto<TSource> PageQuery<TSource>(this IQueryable<TSource> source, PaginationDto pagination)
        {
            var pagedResults = new PaginatedResultDto<TSource>();

            if (pagination != null)
            {
                var query = source;
                int totalCount = 0;

                if (pagination.IncludeTotal)
                {
                    totalCount = query.Count();
                }

                if (pagination.Skip > 0)
                {
                    query = query.Skip(pagination.Skip);
                }

                if (pagination.Take > 0)
                {
                    query = query.Take(pagination.Take);
                }

                pagedResults.Items = query.ToList();
                pagedResults.TotalCount = totalCount;
            }

            return pagedResults;
        }

        public static PaginatedResultDto<TSource> PageQuery<TSource>(this IEnumerable<TSource> source, PaginationDto pagination)
        {
            var pagedResults = new PaginatedResultDto<TSource>();

            if (pagination != null)
            {
                var query = source;
                int totalCount = 0;

                if (pagination.IncludeTotal)
                {
                    totalCount = query.Count();
                }

                if (pagination.Skip > 0)
                {
                    query = query.Skip(pagination.Skip);
                }

                if (pagination.Take > 0)
                {
                    query = query.Take(pagination.Take);
                }

                pagedResults.Items = query.ToList();
                pagedResults.TotalCount = totalCount;
            }

            return pagedResults;
        }

        public static IEnumerable<T> MultipleSort<T>(this IEnumerable<T> data, SortFieldEnum sortField, List<SortColumnDto> sortColumn)
        {
            var sortExpressions = new List<Tuple<string, string>>();
            for (int i = 0; i < sortColumn.Count(); i++)
            {
                string fieldName = string.Empty;

                switch (sortField)
                {
                    case SortFieldEnum.User:
                        {
                            fieldName = UserFields.GetName(sortColumn[i].FieldCode);
                            break;
                        }
                    case SortFieldEnum.Group:
                        {
                            fieldName = GroupFields.GetName(sortColumn[i].FieldCode);
                            break;
                        }
                    case SortFieldEnum.Role:
                        {
                            fieldName = RoleFields.GetName(sortColumn[i].FieldCode);
                            break;
                        }
                    case SortFieldEnum.Product:
                        {
                            fieldName = ProductFields.GetName(sortColumn[i].FieldCode);
                            break;
                        }
                    case SortFieldEnum.UploadedConvertrFile:
                        {
                            fieldName = UploadedConvertrFileFields.GetName(sortColumn[i].FieldCode);
                            break;
                        }
                }

                var sortOrder = (sortColumn[i].Direction.Length > 1) ? sortColumn[i].Direction.Trim().ToLower() : "asc";

                sortExpressions.Add(new Tuple<string, string>(fieldName, sortOrder));
            }

            // No sorting needed  
            if ((sortExpressions == null) || (sortExpressions.Count <= 0))
            {
                return data;
            }

            IEnumerable<T> query = from item in data select item;
            IOrderedEnumerable<T> orderedQuery = null;
            for (int i = 0; i < sortExpressions.Count; i++)
            {
                var index = i;
                Func<T, object> expression = item => item.GetType().GetProperty(sortExpressions[index].Item1).GetValue(item, null);

                if (sortExpressions[index].Item2 == "asc")
                {
                    orderedQuery = (index == 0) ? query.OrderBy(expression) : orderedQuery.ThenBy(expression);
                }
                else
                {
                    orderedQuery = (index == 0) ? query.OrderByDescending(expression) : orderedQuery.ThenByDescending(expression);
                }
            }

            query = orderedQuery;

            return query;
        }
    }
}
