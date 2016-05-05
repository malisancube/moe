using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aims.Core;
using Aims.Utility;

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
    }
}