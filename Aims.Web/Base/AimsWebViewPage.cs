using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Core;
using Aims.Utility;
using Aims.Web.Controllers;

namespace Aims.Web
{
    public abstract class AimsWebViewPage : WebViewPage
    {
        [Inject]
        public ICacheClient UserCache { get; set; }

        [Inject]
        public IDependencyResolver Resolver { get; set; }

        public override void InitHelpers()
        {
            base.InitHelpers();
        }

        public bool IsAuthorisedFor(Func<ResourceItem, bool> predicate)
        {
            if (predicate.Invoke(ResourceItem.HQ))
            {

            }
            return true;
        }

        public bool IsAuthorisedFor<T>(Func<ResourceItem, bool> predicate, Func<T, bool> item)
        {

            return true;
        }

        public bool CanCreate(Func<ResourceItem, bool> predicate)
        {

            return true;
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

        public bool IsAuthorisedFor(Func<ResourceItem, bool> predicate)
        {
            if (predicate.Invoke(ResourceItem.HQ))
            {

            }
            return true;
        }

        public bool IsAuthorisedFor<T>(Func<ResourceItem, bool> predicate, Func<T, bool> item)
        {

            return true;
        }

        public bool CanCreate(Func<ResourceItem, bool> predicate)
        {

            return true;
        }
    }
}