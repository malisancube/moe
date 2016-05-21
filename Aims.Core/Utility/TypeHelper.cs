namespace Aims.Utility
{
    #region References

    using System;

    #endregion

    public static class TypeHelper
    {
        public static Type ResolveType(string fullTypeName, Type expectedBase = null)
        {
            var type = Type.GetType(fullTypeName);
            if (type == null)
            {
                // Message("Unable to resolve type: \"{0}\".", fullTypeName);
                return null;
            }

            if (expectedBase != null && !expectedBase.IsAssignableFrom(type))
            {
                // Message("Type \"{0}\" must be assignable to type: \"{1}\".", fullTypeName, expectedBase.FullName);
                return null;
            }

            return type;
        }
    }
}