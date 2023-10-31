using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Quartz.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class QuartzJobConfigAttribute : Attribute
    {
        public string Cron { get; set; }
        public string Name { set; get; }
        public string Group { set; get; }
        public bool IsStartNow { set; get; } = true;
    }
}
