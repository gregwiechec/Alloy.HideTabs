using System;

namespace Alloy.HideTabs.VisibilityAttributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class ShowTabWhenPropertyInRangeAttribute : TabVisibilityAttributeBase
    {
        public ShowTabWhenPropertyInRangeAttribute(string tabName, params object[] values) : base(tabName, values)
        {
        }
    }
}
