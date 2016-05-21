using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aims.Areas.ModIndicator.Models;
using Aims.Models;
using Aims.Areas.ModProject.Models;
using Aims.Areas.ModBusinessPlan.Models;
namespace Aims.Areas.ModIndicator.ViewModel
{
    public class IndicatorDetail
    {
        private AimsDataContext db = new AimsDataContext();

        public Indicator indicator {get;set;}
        public List<IndicatorAggregator> IndicatorAggregators { get; set; }
        public List<IndicatorReference> IndicatorReferences { get; set; }
        public List<IndicatorAlias> IndicatorAliases { get; set; }
        public List<StrategicDirectionIndicator> StrategicDirectionIndicators { get; set; }
        public List<HealthSystemBlockIndicator> HealthSystemBlockIndicators { get; set; }
        public List<Aggregator> Aggregators { get; set; }
        public List<AggregatorDisaggregator> AggregatorDisaggregators { get; set; }
        public List<Aggregator> getAggregators()
        {
            Aggregators = db.Aggregators.ToList();

            return Aggregators;
        }


        public List<AggregatorDisaggregator> getAggregatorDisaggregatorByAggregatorId(Guid aggregatorId)
        {
            AggregatorDisaggregators = db.AggregatorDisaggregators.Where(ad => ad.aggregatorId.Equals(aggregatorId)).ToList();

            return AggregatorDisaggregators;
        
        }
        public Indicator getIndicatorById(Guid indicatorId)
        {
            indicator = db.Indicators.Find(indicatorId);
            return indicator;
        }
        public List<IndicatorAggregator> getIndicatorAggregatorsById(Guid indicatorId)
        {
            IndicatorAggregators = db.IndicatorAggregators.Where(ia => ia.indicatorId == indicatorId).ToList();
            return IndicatorAggregators;
        }
        public List<IndicatorReference> getReferencesById(Guid indicatorId)
        {
            IndicatorReferences = db.IndicatorReferences.Where(ir => ir.indicatorId == indicatorId).ToList();
            return IndicatorReferences;
        }
        public List<IndicatorAlias> getIndicatorAliasById(Guid indicatorId)
        {
            IndicatorAliases = db.IndicatorAlias.Where(ia => ia.indicatorId==indicatorId).ToList();
            return IndicatorAliases;
        }
        public List<HealthSystemBlockIndicator> getHealthSystemBlocksById(Guid indicatorId)
        {
            HealthSystemBlockIndicators = db.HealthSystemBlockIndicators.Where(ihs => ihs.indicatorId == indicatorId).ToList();
            return HealthSystemBlockIndicators;
        }
        public List<StrategicDirectionIndicator> getStrategicDirectionsById(Guid indicatorId)
        {
            StrategicDirectionIndicators = db.StrategicDirectionIndicators.Where(isd => isd.indicatorId == indicatorId).ToList();
            return StrategicDirectionIndicators;
        }
        
    }
}