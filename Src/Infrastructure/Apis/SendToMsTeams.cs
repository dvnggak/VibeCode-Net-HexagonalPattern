// ------------------------------------------------------------------------------------
// SendToMsTeams.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using MsCbm.Application.Common.Models;
using Newtonsoft.Json;
using Serilog;

namespace MsCbm.Infrastructure.Apis;

/// <summary>
/// SendToMsTeams
/// </summary>
public static class SendToMsTeams
{
    private static readonly ILogger Logger = Log.ForContext(typeof(SendToMsTeams));

    /// <summary>
    /// SendToMsTeam
    /// </summary>
    /// <param name="appSetting"></param>
    /// <param name="tmpl"></param>
    /// <returns></returns>
    public static async Task Send(AppSetting appSetting, MsTeamTemplate tmpl)
    {
        using var client = new HttpClient(new HttpHandler(new HttpClientHandler()));
        client.DefaultRequestHeaders.Add(appSetting.Bot.Header, appSetting.Bot.Secret);
        var str = JsonConvert.SerializeObject(tmpl);
        var count = Encoding.UTF8.GetByteCount(str);

        if (count > Constants.MsTeamsMaxSizeInBytes)
        {
            Logger.Warning($"Cancelling sending message to teams. Size message too large ({count} byte)");
        }
        else
        {
            var content = new StringContent(str, Encoding.UTF8, Constants.HeaderJson);
            var response = client.PostAsync(new Uri(appSetting.Bot.Address), content);
            await response;
        }
    }
}