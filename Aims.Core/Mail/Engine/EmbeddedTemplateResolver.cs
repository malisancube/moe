

#pragma warning disable 618

namespace RazorSharpEmail
{
    using System;
    using System.IO;
    using System.Reflection;
    using System.Text;

    using RazorEngine.Templating;

    /// <summary>
    ///     Resolves templates embedded as resources in a target assembly.
    /// </summary>
    public class EmbeddedTemplateResolver : ITemplateResolver
    {
        private readonly Assembly _assembly;

        private readonly string _templateNamespace;

        /// <summary>
        ///     Specify an assembly and the template namespace manually.
        /// </summary>
        /// <param name="assembly">The assembly where the templates are embedded.</param>
        /// <param name="templateNamespace"></param>
        public EmbeddedTemplateResolver(Assembly assembly, string templateNamespace)
        {
            if (assembly == null)
            {
                throw new ArgumentNullException("assembly");
            }

            if (templateNamespace == null)
            {
                throw new ArgumentNullException("templateNamespace");
            }

            this._assembly = assembly;
            this._templateNamespace = templateNamespace;
        }

        /// <summary>
        ///     Uses a type reference to resolve the assembly and namespace where the template resources are embedded.
        /// </summary>
        /// <param name="type">The type whose namespace is used to scope the manifest resource name.</param>
        public EmbeddedTemplateResolver(Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException("type");
            }

            this._assembly = Assembly.GetAssembly(type);
            this._templateNamespace = type.Namespace;
        }

        public string Resolve(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException("name");
            }

            name = name.Replace('\\', '.').Replace('-', '_');

            Stream stream = this._assembly.GetManifestResourceStream("{0}.{1}".FormatWith(this._templateNamespace, name));

            if (stream == null)
            {
                throw new ArgumentException("EmbeddedResourceNotFound");
            }

            string template = this.ReadToEnd(stream);
            return template;
        }

        private string ReadToEnd(Stream stream)
        {
            var buffer = new byte[32768];

            var ms = new MemoryStream();
            while (true)
            {
                int read = stream.Read(buffer, 0, buffer.Length);
                if (read <= 0)
                {
                    break;
                }

                ms.Write(buffer, 0, read);
            }

            ms.Close();
            return Encoding.UTF8.GetString(ms.ToArray());
        }
    }
}