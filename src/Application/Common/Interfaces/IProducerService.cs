// ------------------------------------------------------------------------------------
// IProducerService.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System.Threading.Tasks;

namespace MsCbm.Application.Common.Interfaces;

/// <summary>
/// IProducerService
/// </summary>
public interface IProducerService
{
    /// <summary>
    /// SendAsync
    /// </summary>
    /// <param name="topic"></param>
    /// <param name="message"></param>
    /// <returns></returns>
    Task<bool> SendAsync(string topic, string message);
}