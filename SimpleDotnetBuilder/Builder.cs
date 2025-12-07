using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SimpleDotnetBuilder
{
    /// <summary>
    /// An universal builder for type <typeparamref name="T"/>.
    /// Allows configuring object properties using a fluent API.
    /// </summary>
    /// <typeparam name="T">The type of object to build.</typeparam>
    public class Builder<T> where T : new()
    {
        /// <summary>
        /// The object currently being built by the builder.
        /// </summary>
        public T Buildable { get; private set; }

        /// <summary>
        /// Creates a new builder with a new instance of type <typeparamref name="T"/>.
        /// </summary>
        public Builder()
        {
            Buildable = new();
        }

        /// <summary>
        /// Creates a builder for an existing instance of type <typeparamref name="T"/>.
        /// Useful for nested builders.
        /// </summary>
        /// <param name="existing">An existing object instance.</param>
        public Builder(T existing)
        {
            Buildable = existing;
        }

        /// <summary>
        /// Creates a new builder for type <typeparamref name="T"/>.
        /// </summary>
        /// <returns>A new builder instance.</returns>
        public static Builder<T> Create() => new();


        /// <summary>
        /// Sets a property value on the object.
        /// </summary>
        /// <typeparam name="TProperty">The type of the property.</typeparam>
        /// <param name="expression">An expression pointing to the property (e.g., x => x.Name).</param>
        /// <param name="value">The value to set.</param>
        /// <returns>The same builder, enabling chained calls.</returns>
        public Builder<T> Set<TProperty>(Expression<Func<T, TProperty>> expression, TProperty value)
        {
            var propertyInfo = GetPropertyInfo(expression);
            propertyInfo.SetValue(Buildable, value);
            return this;
        }

        /// <summary>
        /// Sets a property value on a nested object using another builder.
        /// </summary>
        /// <typeparam name="TProperty">The type of the property, which must be a class.</typeparam>
        /// <param name="expression">An expression pointing to the property (e.g., x => x.Address).</param>
        /// <param name="nested">An action configuring the nested builder.</param>
        /// <returns>The same builder, enabling chained calls.</returns>
        public Builder<T> Set<TProperty>(Expression<Func<T, TProperty>> expression, Action<Builder<TProperty>> nested) where TProperty : class, new()
        {
            var nestedObj = new TProperty();
            nested(new Builder<TProperty>(nestedObj));
            GetPropertyInfo(expression).SetValue(Buildable, nestedObj);
            return this;
        }

        /// <summary>
        /// Alias for the <see cref="Set{TProperty}"/> method.
        /// Provides a more idiomatic fluent API.
        /// </summary>
        /// <typeparam name="TProperty">The type of the property.</typeparam>
        /// <param name="expr">An expression pointing to the property.</param>
        /// <param name="value">The value to set.</param>
        /// <returns>The same builder.</returns>
        public Builder<T> With<TProperty>(Expression<Func<T, TProperty>> expr, TProperty value) => Set(expr, value);

        /// <summary>
        /// Returns the built object.
        /// </summary>
        /// <returns>The built object of type <typeparamref name="T"/>.</returns>
        public T Build()
        {
            return Buildable;
        }

        /// <summary>
        /// Retrieves property information from a lambda expression.
        /// </summary>
        /// <typeparam name="TObj">The object type.</typeparam>
        /// <typeparam name="TProperty">The property type.</typeparam>
        /// <param name="expression">An expression pointing to the property.</param>
        /// <returns>A <see cref="PropertyInfo"/> object representing the property.</returns>
        /// <exception cref="ArgumentException">Thrown if the expression does not point to a property.</exception>
        private static PropertyInfo GetPropertyInfo<T, TProperty>(Expression<Func<T, TProperty>> expression)
        {
            if (expression.Body is MemberExpression member)
            {
                return (PropertyInfo)member.Member;
            }

            if (expression.Body is UnaryExpression unary && unary.Operand is MemberExpression memberExpr)
            {
                return (PropertyInfo)memberExpr.Member;
            }

            throw new ArgumentException("Expression does not point to a property.", nameof(expression));
        }
    }
}