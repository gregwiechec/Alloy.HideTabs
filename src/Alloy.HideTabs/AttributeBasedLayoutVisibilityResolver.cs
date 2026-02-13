using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Alloy.HideTabs.VisibilityAttributes;
using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;

namespace Alloy.HideTabs
{
    [ServiceConfiguration(typeof(ILayoutVisibilityResolver))]
    public class AttributeBasedLayoutVisibilityResolver : ILayoutVisibilityResolver
    {
        public IEnumerable<string> GetHiddenTabs(IContent content)
        {
            var result = new List<string>();

            var modelType = content.GetOriginalType();
            foreach (var property in modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var attributes = property.GetCustomAttributes();
                foreach (var attribute in attributes.OfType<TabVisibilityAttributeBase>())
                {
                    if (attribute is ShowTabWhenPropertyEqualsAttribute showAttr)
                    {
                        if (showAttr.Value.Equals(content.Property[property.Name].Value) == false)
                        {
                            result.Add(showAttr.TabName);
                        }
                    }
                    else if (attribute is HideTabWhenPropertyEqualsAttribute hideAttr)
                    {
                        if (hideAttr.Value.Equals(content.Property[property.Name].Value) == true)
                        {
                            result.Add(hideAttr.TabName);
                        }
                    }
                    else if (attribute is ShowTabWhenPropertyInRangeAttribute rangeAttr)
                    {
                        if (!(rangeAttr.Value as object[])?.Any(x => x.Equals(content.Property[property.Name].Value)) ?? false)
                        {
                            result.Add(rangeAttr.TabName);
                        }
                    }
                }
            }

            return result.GroupBy(x => x).Select(x => x.FirstOrDefault());
        }

        public IEnumerable<string> GetHiddenProperties(IContent content)
        {
            var result = new List<string>();

            var modelType = content.GetOriginalType();
            foreach (var property in modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var attributes = property.GetCustomAttributes();
                foreach (var attribute in attributes.OfType<PropertyVisibilityAttributeBase>())
                {
                    if (attribute is ShowPropertyWhenValueEqualsAttribute showAttr)
                    {
                        if (showAttr.Value.Equals(content.Property[property.Name].Value) == false)
                        {
                            result.Add(showAttr.PropertyName);
                        }
                    }
                    else if (attribute is HidePropertyWhenValueEquals hideAttr)
                    {
                        if (hideAttr.Value.Equals(content.Property[property.Name].Value) == true)
                        {
                            result.Add(hideAttr.PropertyName);
                        }
                    }
                    else if (attribute is ShowPropertyWhenValueInRangeAttribute rangeAttr)
                    {
                        if (!(rangeAttr.Value as object[])?.Any(x => x.Equals(content.Property[property.Name].Value)) ?? false)
                        {
                            result.Add(rangeAttr.PropertyName);
                        }
                    }
                }
            }

            return result.GroupBy(x => x).Select(x => x.FirstOrDefault());
        }
    }
}
