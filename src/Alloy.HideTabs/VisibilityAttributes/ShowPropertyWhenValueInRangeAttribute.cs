using System;

namespace Alloy.HideTabs.VisibilityAttributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class ShowPropertyWhenValueInRangeAttribute : PropertyVisibilityAttributeBase
    {
        public ShowPropertyWhenValueInRangeAttribute(string propertyName, params object[] values) : base(propertyName, values)
        {
        }
    }
}
