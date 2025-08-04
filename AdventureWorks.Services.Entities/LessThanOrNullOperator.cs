using System;
using System.Linq.Expressions;
using Xomega.Framework.Operators;

namespace AdventureWorks.Services.Entities;

public class LessThanOrNullOperator : LessThanOperator
{
    public override string[] GetNames() => ["LT_NL"];

    protected override Expression BuildExpression<TElement, TValue>(
        Expression<Func<TElement, TValue>> prop, params Expression<Func<TValue>>[] vals)
        => prop.Body.Type.IsValueType && Nullable.GetUnderlyingType(prop.Body.Type) == null ?
            base.BuildExpression(prop, vals) : // use LessThan if non-nullable:
            Expression.Or(
                Expression.LessThan(prop.Body, vals[0].Body),
                Expression.Equal(prop.Body, Expression.Constant(null))
            );

    protected override bool Match(object value, params object[] criteria)
        => criteria[0] == null || base.Match(value, criteria);
}
