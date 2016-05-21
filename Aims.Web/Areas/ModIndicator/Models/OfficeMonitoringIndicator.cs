using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Aims.Areas.ModAmrefOffice.Models;
using Aims.Areas.ModIndicator.Models;

namespace Aims.Web.Areas.ModIndicator.Models
{
public    class OfficeMonitoringIndicator
    {
        public Guid Id { get; set; }

        public Guid amrefOfficeId { get; set; }

        public Guid indicatorId { get; set; }

        public bool active { get; set; }

        public virtual AmrefOffice AmrefOffices { get; set; }

        public virtual Indicator Indicators { get; set; }
    }
}
