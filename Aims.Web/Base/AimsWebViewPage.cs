using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Core;
using Aims.Models;
using Aims.Utility;
using Aims.Web.Controllers;

namespace Aims.Web
{
    public abstract class AimsWebViewPage : WebViewPage
    {

        [Inject]
        public IDependencyResolver Resolver { get; set; }

        public override void InitHelpers()
        {
            base.InitHelpers();
        }


        public bool IsAuthorisedFor<T>(Func<T> selector) where T : struct
        {
            ResourceItem selected;
            Enum.TryParse(selector().ToString(), out selected);
            switch (selected)
            {
                case ResourceItem.Proposal:
                    return User.IsInRole($"{ResourceItem.Proposal}".ToLower());
                case ResourceItem.BusinessPlan:
                    return User.IsInRole($"{ResourceItem.BusinessPlan}".ToLower());
                case ResourceItem.CEO:
                    return User.IsInRole($"{ResourceItem.CEO}".ToLower());
                case ResourceItem.CPO:
                    return User.IsInRole($"{ResourceItem.CPO}".ToLower());
                case ResourceItem.Country:
                    return User.IsInRole($"{ResourceItem.Country}".ToLower());
                case ResourceItem.Donor:
                    return User.IsInRole($"{ResourceItem.Donor}".ToLower());
                case ResourceItem.HQ:
                    return User.IsInRole($"{ResourceItem.HQ}".ToLower());
                case ResourceItem.Indicator:
                    return User.IsInRole($"{ResourceItem.Indicator}".ToLower());
                case ResourceItem.Program:
                    return User.IsInRole($"{ResourceItem.Program}".ToLower());
                case ResourceItem.Project:
                    return User.IsInRole($"{ResourceItem.Project}".ToLower());
            }
            return false;
        }

        public bool IsAuthorisedFor<T, TR>(Func<T> selector, Guid id) where T : struct where TR : IEntity
        {
            ResourceItem selected;
            Enum.TryParse(selector().ToString(), out selected);
            switch (selected)
            {
                case ResourceItem.Proposal:
                    return User.IsInRole($"{ResourceItem.Proposal}:{id}".ToLower());
                case ResourceItem.BusinessPlan:
                    return User.IsInRole($"{ResourceItem.BusinessPlan}:{id}".ToLower());
                case ResourceItem.CEO:
                    return User.IsInRole($"{ResourceItem.CEO}:{id}".ToLower());
                case ResourceItem.CPO:
                    return User.IsInRole($"{ResourceItem.CPO}:{id}".ToLower());
                case ResourceItem.Country:
                    return User.IsInRole($"{ResourceItem.Country}:{id}".ToLower());
                case ResourceItem.Donor:
                    return User.IsInRole($"{ResourceItem.Donor}:{id}".ToLower());
                case ResourceItem.HQ:
                    return User.IsInRole($"{ResourceItem.HQ}:{id}".ToLower());
                case ResourceItem.Indicator:
                    return User.IsInRole($"{ResourceItem.Indicator}:{id}".ToLower());
                case ResourceItem.Program:
                    return User.IsInRole($"{ResourceItem.Program}:{id}".ToLower());
                case ResourceItem.Project:
                    return User.IsInRole($"{ResourceItem.Project}:{id}".ToLower());
            }
            return false;
        }

        public bool CanCreate<T>(Func<T> selector) where T : struct
        {
            ResourceItem selected;
            Enum.TryParse(selector().ToString(), out selected);
            switch (selected)
            {
                case ResourceItem.Proposal:
                    return User.IsInRole($"{ResourceItem.Proposal}:create".ToLower());
                case ResourceItem.BusinessPlan:
                    return User.IsInRole($"{ResourceItem.BusinessPlan}:create".ToLower());
                case ResourceItem.CEO:
                    return User.IsInRole($"{ResourceItem.CEO}:create".ToLower());
                case ResourceItem.CPO:
                    return User.IsInRole($"{ResourceItem.CPO}:create".ToLower());
                case ResourceItem.Country:
                    return User.IsInRole($"{ResourceItem.Country}:create".ToLower());
                case ResourceItem.Donor:
                    return User.IsInRole($"{ResourceItem.Donor}:create".ToLower());
                case ResourceItem.HQ:
                    return User.IsInRole($"{ResourceItem.HQ}:create".ToLower());
                case ResourceItem.Indicator:
                    return User.IsInRole($"{ResourceItem.Indicator}:create".ToLower());
                case ResourceItem.Program:
                    return User.IsInRole($"{ResourceItem.Program}:create".ToLower());
                case ResourceItem.Project:
                    return User.IsInRole($"{ResourceItem.Project}:create".ToLower());
            }
            return false;
        }
    }

    public abstract class AimsWebViewPage<TModel> : AimsWebViewPage
    {
        [Inject]
        public ICacheClient UserCache { get; set; }

        [Inject]
        public IDependencyResolver Resolver { get; set; }

        public override void InitHelpers()
        {
        }

        public bool IsAuthorisedFor<T>(Func<T> selector) where T : struct
        {
            ResourceItem selected;
            Enum.TryParse(selector().ToString(), out selected);
            switch (selected)
            {
                case ResourceItem.Proposal:
                    return User.IsInRole($"{ResourceItem.Proposal}".ToLower());
                case ResourceItem.BusinessPlan:
                    return User.IsInRole($"{ResourceItem.BusinessPlan}".ToLower());
                case ResourceItem.CEO:
                    return User.IsInRole($"{ResourceItem.CEO}".ToLower());
                case ResourceItem.CPO:
                    return User.IsInRole($"{ResourceItem.CPO}".ToLower());
                case ResourceItem.Country:
                    return User.IsInRole($"{ResourceItem.Country}".ToLower());
                case ResourceItem.Donor:
                    return User.IsInRole($"{ResourceItem.Donor}".ToLower());
                case ResourceItem.HQ:
                    return User.IsInRole($"{ResourceItem.HQ}".ToLower());
                case ResourceItem.Indicator:
                    return User.IsInRole($"{ResourceItem.Indicator}".ToLower());
                case ResourceItem.Program:
                    return User.IsInRole($"{ResourceItem.Program}".ToLower());
                case ResourceItem.Project:
                    return User.IsInRole($"{ResourceItem.Project}".ToLower());
            }
            return false;
        }

        public bool IsAuthorisedFor<T, TR>(Func<T> selector, Guid id) where T : struct where TR : IEntity
        {
            ResourceItem selected;
            Enum.TryParse(selector().ToString(), out selected);
            switch (selected)
            {
                case ResourceItem.Proposal:
                    return User.IsInRole($"{ResourceItem.Proposal}:{id}".ToLower());
                case ResourceItem.BusinessPlan:
                    return User.IsInRole($"{ResourceItem.BusinessPlan}:{id}".ToLower());
                case ResourceItem.CEO:
                    return User.IsInRole($"{ResourceItem.CEO}:{id}".ToLower());
                case ResourceItem.CPO:
                    return User.IsInRole($"{ResourceItem.CPO}:{id}".ToLower());
                case ResourceItem.Country:
                    return User.IsInRole($"{ResourceItem.Country}:{id}".ToLower());
                case ResourceItem.Donor:
                    return User.IsInRole($"{ResourceItem.Donor}:{id}".ToLower());
                case ResourceItem.HQ:
                    return User.IsInRole($"{ResourceItem.HQ}:{id}".ToLower());
                case ResourceItem.Indicator:
                    return User.IsInRole($"{ResourceItem.Indicator}:{id}".ToLower());
                case ResourceItem.Program:
                    return User.IsInRole($"{ResourceItem.Program}:{id}".ToLower());
                case ResourceItem.Project:
                    return User.IsInRole($"{ResourceItem.Project}:{id}".ToLower());
            }
            return false;
        }

        public bool CanCreate<T>(Func<T> selector) where T : struct
        {
            ResourceItem selected;
            Enum.TryParse(selector().ToString(), out selected);
            switch (selected)
            {
                case ResourceItem.Proposal:
                    return User.IsInRole($"{ResourceItem.Proposal}:create".ToLower());
                case ResourceItem.BusinessPlan:
                    return User.IsInRole($"{ResourceItem.BusinessPlan}:create".ToLower());
                case ResourceItem.CEO:
                    return User.IsInRole($"{ResourceItem.CEO}:create".ToLower());
                case ResourceItem.CPO:
                    return User.IsInRole($"{ResourceItem.CPO}:create".ToLower());
                case ResourceItem.Country:
                    return User.IsInRole($"{ResourceItem.Country}:create".ToLower());
                case ResourceItem.Donor:
                    return User.IsInRole($"{ResourceItem.Donor}:create".ToLower());
                case ResourceItem.HQ:
                    return User.IsInRole($"{ResourceItem.HQ}:create".ToLower());
                case ResourceItem.Indicator:
                    return User.IsInRole($"{ResourceItem.Indicator}:create".ToLower());
                case ResourceItem.Program:
                    return User.IsInRole($"{ResourceItem.Program}:create".ToLower());
                case ResourceItem.Project:
                    return User.IsInRole($"{ResourceItem.Project}:create".ToLower());
            }
            return false;
        }
    }
}