using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Base
{
    public class PaginatedResultModel<TModel>
    {
        public PaginatedResultModel()
        {
            Items = Enumerable.Empty<TModel>();
        }

        public IEnumerable<TModel> Items { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public int TotalCount { get; set; }
        public string LastPaginationToken { get; set; }

        public PaginatedResultModel<TSelectModel> Select<TSelectModel>(Func<TModel, TSelectModel> selector)
        {
            var newPagedModel = new PaginatedResultModel<TSelectModel>();
            newPagedModel.Items = Items
                                        .Select(selector)
                                        .ToList();
            newPagedModel.Skip = Skip;
            newPagedModel.Take = Take;
            newPagedModel.TotalCount = TotalCount;

            return newPagedModel;
        }

        public static PaginatedResultModel<TModel> FromPaginatedItems(IEnumerable<TModel> items, int totalCount, int skip = 0, int take = 0)
        {
            var newPagedModel = new PaginatedResultModel<TModel>();
            newPagedModel.Items = items;
            newPagedModel.Skip = skip;
            newPagedModel.Take = take;
            newPagedModel.TotalCount = totalCount;

            return newPagedModel;
        }
    }
}
