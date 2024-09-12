using Amazon.DynamoDBv2.DocumentModel;
using EFO.LD.Core.Enums;

namespace EFO.LD.Repositories.DynamoDB
{
    public static class FilterOperatorEnumExtension
    {
        public static QueryOperator? ToQueryOperator(this FilterOperatorEnum filterOperator)
        {
            switch (filterOperator)
            {
                case FilterOperatorEnum.GreaterThan:
                    return QueryOperator.GreaterThan;

                case FilterOperatorEnum.GreaterThanOrEqualTo:
                    return QueryOperator.GreaterThanOrEqual;

                case FilterOperatorEnum.LessThan:
                    return QueryOperator.LessThan;

                case FilterOperatorEnum.LessThanOrEqualTo:
                    return QueryOperator.LessThanOrEqual;

                case FilterOperatorEnum.EqualTo:
                    return QueryOperator.Equal;

                //case FilterOperatorEnum.NotEqualTo:
                //    break;

                case FilterOperatorEnum.BeginsWith:
                    return QueryOperator.BeginsWith;
            }

            return null;
        }
    }
}
