//--------------------------------------------------------------------------
// 
//  Copyright (c) Microsoft Corporation.  All rights reserved. 
// 
//  File: ParallelAlgorithms_Common.cs
//
//--------------------------------------------------------------------------

#if !SILVERLIGHT && !PFX_LEGACY_3_5

namespace System.Threading.Algorithms
{
    #region References

    using Tasks;

    #endregion

    /// <summary>
    ///     Provides parallelized algorithms for common operations.
    /// </summary>
    public static partial class ParallelAlgorithms
    {
        // Default, shared instance of the ParallelOptions class.  This should not be modified.
        private static readonly ParallelOptions s_defaultParallelOptions = new ParallelOptions();
    }
}

#endif