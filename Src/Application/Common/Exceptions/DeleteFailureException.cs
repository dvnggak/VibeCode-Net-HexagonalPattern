// ------------------------------------------------------------------------------------
// DeleteFailureException.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Runtime.Serialization;

namespace MsCbm.Application.Common.Exceptions;

/// <summary>
/// DeleteFailureException
/// </summary>
[Serializable]
public class DeleteFailureException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteFailureException"/> class.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="key"></param>
    /// <param name="message"></param>
    public DeleteFailureException(string name, object key, string message)
        : base($"Deletion of entity \"{name}\" ({key}) failed. {message}")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DeleteFailureException"/> class.
    /// </summary>
    /// <param name="info"></param>
    /// <param name="context"></param>
    protected DeleteFailureException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
}