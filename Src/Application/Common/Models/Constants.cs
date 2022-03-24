// ------------------------------------------------------------------------------------
// Constants.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System.Collections.Generic;

namespace MsCbm.Application.Common.Models;

/// <summary>
/// Constants
/// </summary>
public readonly record struct Constants
{
    /// <summary>
    /// DefaultPageSize
    /// </summary>
    public const int DefaultPageSize = 10;

    /// <summary>
    /// DefaultPageSize
    /// </summary>
    public const int DefaultPageNumber = 1;

    /// <summary>
    /// SyncDateFormat
    /// </summary>
    public const string SyncDateFormat = "yyyyMMddHHmmss";

    #region environment

    /// <summary>
    /// EnvirontmentNameTest
    /// </summary>
    public const string EnvirontmentNameTest = "Test";

    #endregion environment

    #region header

    /// <summary>
    /// OcpApimSubscriptionKey
    /// </summary>
    public const string HeaderOcpApimSubscriptionKey = "Ocp-Apim-Subscription-Key";

    /// <summary>
    /// HeaderJson
    /// </summary>
    public const string HeaderJson = "application/json";

    /// <summary>
    /// HeaderPdf
    /// </summary>
    public const string HeaderPdf = "application/pdf";

    /// <summary>
    /// HeaderTextPlain
    /// </summary>
    public const string HeaderTextPlain = "text/plain";

    /// <summary>
    /// HeaderOctetStream
    /// </summary>
    public const string HeaderOctetStream = "application/octet-stream";

    /// <summary>
    /// HeaderProblemJson
    /// </summary>
    public const string HeaderProblemJson = "application/problem+json";

    /// <summary>
    /// HeaderTextCsv
    /// </summary>
    public const string HeaderTextCsv = "text/csv";

    /// <summary>
    /// HeaderExcelXls
    /// </summary>
    public const string HeaderExcelXls = "application/vnd.ms-excel";

    /// <summary>
    /// HeaderExcelXlsx
    /// </summary>
    public const string HeaderExcelXlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>
    /// HeaderImageJpg
    /// </summary>
    public const string HeaderImageJpg = "image/jpg";

    /// <summary>
    /// HeaderMultipart
    /// </summary>
    public const string HeaderMultipart = "multipart/form-data";

    /// <summary>
    /// HeaderIfNoneMatch
    /// </summary>
    public const string HeaderIfNoneMatch = "If-None-Match";

    /// <summary>
    /// HeaderETag
    /// </summary>
    public const string HeaderETag = "ETag";

    #endregion header

    #region redis

    /// <summary>
    /// RedisSubKeyConsumeMessage
    /// </summary>
    public const string RedisSubKeyConsumeMessage = "ConsumeMessage";

    /// <summary>
    /// RedisSubKeyProduceMessage
    /// </summary>
    public const string RedisSubKeyProduceMessage = "ProduceMessage";

    /// <summary>
    /// RedisSubKeyHttpRequest
    /// </summary>
    public const string RedisSubKeyHttpRequest = "HttpRequest";

    #endregion redis

    #region  system

    /// <summary>
    /// SystemName
    /// </summary>
    public const string SystemName = "System";

    /// <summary>
    /// SystemCustomerName
    /// </summary>
    public const string SystemCustomerName = "PT. United Tractors";

    /// <summary>
    /// SystemEmail
    /// </summary>
    public const string SystemEmail = "system@unitedtractors.com";

    /// <summary>
    /// SystemClientId
    /// </summary>
    public const string SystemClientId = "cbmapps1";

    #endregion system

    #region  api

    /// <summary>
    /// ApiErrorDescription
    /// </summary>
    public readonly record struct ApiErrorDescription
    {
        /// <summary>
        /// BadRequest
        /// </summary>
        public const string BadRequest = "BadRequest";

        /// <summary>
        /// Unauthorized
        /// </summary>
        public const string Unauthorized = "Unauthorized";

        /// <summary>
        /// Forbidden
        /// </summary>
        public const string Forbidden = "Forbidden";

        /// <summary>
        /// InternalServerError
        /// </summary>
        public const string InternalServerError = "InternalServerError";
    }

    #endregion api

    #region  UserAttribute

    /// <summary>
    /// ClientId
    /// </summary>
    public const string ClientId = "client_id";

    /// <summary>
    /// CustomerCode
    /// </summary>
    public const string CustomerCode = "customer_code";

    /// <summary>
    /// PlantFieldName
    /// </summary>
    public const string PlantFieldName = "Plant";

    /// <summary>
    /// CustomerSiteFieldName
    /// </summary>
    public const string CustomerSiteFieldName = "Customer Site";

    /// <summary>
    /// ABCFieldName
    /// </summary>
    public const string ABCFieldName = "ABCInd";

    /// <summary>
    /// CustomerName
    /// </summary>
    public const string CustomerName = "Customer";

    /// <summary>
    /// WorkCenterFieldName
    /// </summary>
    public const string WorkCenterFieldName = "Work Center";

    /// <summary>
    /// All
    /// </summary>
    public const string All = "*";

    /// <summary>
    /// ServiceName
    /// </summary>
    public const string ServiceName = "MsCbm";

    /// <summary>
    /// CustomerSite
    /// </summary>
    public const string CustomerSite = "Customer Site";

    #endregion UserAttribute

    #region  MsTeams

    /// <summary>
    /// MsTeamsServiceName
    /// </summary>
    public const string MsTeamsServiceName = "MsCbm";

    /// <summary>
    /// MsTeamsServiceDomain
    /// </summary>
    public const string MsTeamsServiceDomain = "mscbm.dev-aks.unitedtractors.com";

    /// <summary>
    /// MsTeamsImageWarning
    /// </summary>
    public const string MsTeamsImageWarning = "https://image.flaticon.com/icons/png/512/1537/premium/1537854.png";

    /// <summary>
    /// MsTeamsImageError
    /// </summary>
    public const string MsTeamsImageError = "https://image.flaticon.com/icons/png/512/2100/premium/2100813.png";

    /// <summary>
    /// MsTeamsSummary
    /// </summary>
    public const string MsTeamsSummaryError = "Someting wrong";

    /// <summary>
    /// MsTeamsactivitySubtitleStart
    /// </summary>
    public const string MsTeamsactivitySubtitleStart = "Application has started";

    /// <summary>
    /// MsTeamsactivitySubtitleStop
    /// </summary>
    public const string MsTeamsactivitySubtitleStop = "Application has stopped";

    /// <summary>
    /// MsTeamsThemeColorError
    /// </summary>
    public const string MsTeamsThemeColorError = "#eb090d";

    /// <summary>
    /// MsTeamsThemeColorWarning
    /// </summary>
    public const string MsTeamsThemeColorWarning = "#f7db05";

    /// <summary>
    /// MsTeamsMaxSizeInBytes
    /// </summary>
    public const int MsTeamsMaxSizeInBytes = 5_242_880;

    #endregion MsTeams

    #region  healthcheck

    /// <summary>
    /// DefaultHealthCheckQuery
    /// </summary>
    public const string DefaultHealthCheckQuery = "SELECT \"Id\" From \"Changelogs\" Limit 1";

    /// <summary>
    /// DefaultHealthCheckTimeoutInSeconds
    /// </summary>
    public const int DefaultHealthCheckTimeoutInSeconds = 60;

    /// <summary>
    /// DefaultHealthCheckCpuUsage
    /// </summary>
    public const string DefaultHealthCheckCpuUsage = "CpuUsage";

    /// <summary>
    /// DefaultHealthCheckMemoryUsage
    /// </summary>
    public const string DefaultHealthCheckMemoryUsage = "Memory";

    /// <summary>
    /// DefaultHealthCheckDatabaseName
    /// </summary>
    public const string DefaultHealthCheckDatabaseName = "DB";

    /// <summary>
    /// DefaultHealthCheckUmsName
    /// </summary>
    public const string DefaultHealthCheckUmsName = "UserManagementService";

    /// <summary>
    /// DefaultHealthCheckMLName
    /// </summary>
    public const string DefaultHealthCheckMLName = "MachineLearningService";

    /// <summary>
    /// DefaultHealthCheckGateWayName
    /// </summary>
    public const string DefaultHealthCheckGateWayName = "Gateway";

    /// <summary>
    /// DefaultHealthCheckKafkaName
    /// </summary>
    public const string DefaultHealthCheckKafkaName = "Kafka";

    /// <summary>
    /// DefaultHealthCheckEventHubCBMName
    /// </summary>
    public const string DefaultHealthCheckEventHubCBMName = "EventHubCBM";

    /// <summary>
    /// DefaultHealthCheckEventHubCBM1Name
    /// </summary>
    public const string DefaultHealthCheckEventHubCBM1Name = "EventHubCBM1";

    /// <summary>
    /// DefaultHealthCheckEventHubUCPName
    /// </summary>
    public const string DefaultHealthCheckEventHubUCPName = "EventHubUCP";

    /// <summary>
    /// DefaultHealthCheckRedisName
    /// </summary>
    public const string DefaultHealthCheckRedisName = "Redis";

    /// <summary>
    /// DefaultHealthCheckPercentageUsedDegraded
    /// </summary>
    public const byte DefaultHealthCheckPercentageUsedDegraded = 90;
    #endregion healthcheck

    #region Filter&SortSeparator

    /// <summary>
    /// Comma Separator
    /// </summary>
    public const string EscapedCommaPattern = @"(?<!($|[^\\])(\\\\)*?\\),";

    /// <summary>
    /// Pipe Separator
    /// </summary>
    public const string EscapedPipePattern = @"(?<!($|[^\\])(\\\\)*?\\)\|";

    /// <summary>
    /// Comma Separator
    /// </summary>
    public static readonly string[] Operators =
    {
        "!@=*",
        "!_=*",
        "!=*",
        "!@=",
        "!_=",
        "==*",
        "@=*",
        "_=*",
        "==",
        "!=",
        ">=",
        "<=",
        ">",
        "<",
        "@=",
        "_=",
        "="
    };
    #endregion

    #region EngineSystem

    /// <summary>
    /// Max data
    /// </summary>
    public const int MaxData = 300;

    /// <summary>
    /// WaningMinPercentage
    /// </summary>
    public const int WaningMinPercentage = 40;

    /// <summary>
    /// WaningMaxPercentage
    /// </summary>
    public const int WaningMaxPercentage = 80;

    #endregion

    #region  excelreport

    /// <summary>
    /// ExcelWorksheet
    /// </summary>
    public const string ExcelWorksheet = "Summary Report";

    /// <summary>
    /// ExcelFileName
    /// </summary>
    public const string ExcelFileName = "CBM";

    /// <summary>
    /// ExcelFileNameSecond
    /// </summary>
    public const string ExcelFileNameSecond = "_REPORT_";

    /// <summary>
    /// ExcelExt
    /// </summary>
    public const string ExcelExt = ".xlsx";

    /// <summary>
    /// DateFormat
    /// </summary>
    public const string DateFormat = "yyyy/MM/dd";

    /// <summary>
    /// TimeFormat
    /// </summary>
    public const string TimeFormat = "HH:mm:ss";

    /// <summary>
    /// Blank
    /// </summary>
    public const string Blank = "-";

    #endregion

    #region  validation

    /// <summary>
    /// Maximum Length Base64 in byte
    /// </summary>
    public const int MaximumLengthBase64 = 512 * 1024;

    /// <summary>
    /// Maximum File Size in byte
    /// </summary>
    public const int MaximumFileSize = 3072 * 1024;

    #endregion

    #region  eventhubs

    /// <summary>
    /// EventHubCBM
    /// </summary>
    public const string EventHubCBM = "cbm";

    /// <summary>
    /// EventHubCBM1
    /// </summary>
    public const string EventHubCBM1 = "cbm1";

    /// <summary>
    /// EventHubUCP
    /// </summary>
    public const string EventHubUCP = "ucp";

    /// <summary>
    /// EventHubNameFileProcessing
    /// </summary>
    public const string EventHubNameFileProcessing = "cbm_mscbm_fileprocessing";

    /// <summary>
    /// EventHubNameHC
    /// </summary>
    public const string EventHubNameHC = "cbm_mshc_data";

    /// <summary>
    /// EventHubNamePAP
    /// </summary>
    public const string EventHubNamePAP = "cbm_mspap_data";

    /// <summary>
    /// EventHubNameVHMS
    /// </summary>
    public const string EventHubNameVHMS = "cbm_msvhms_data";

    /// <summary>
    /// EventHubNameUnitModel
    /// </summary>
    public const string EventHubNameUnitModel = "cbm_msvhms_unitmodel";

    /// <summary>
    /// EventHubNamePcar
    /// </summary>
    public const string EventHubNamePcar = "cbm_mscbm_pcar";

    /// <summary>
    /// EventHubNameParameter
    /// </summary>
    public const string EventHubNameParameter = "cbm_mspcar_parameter";

    /// <summary>
    /// EventHubNameMsr
    /// </summary>
    public const string EventHubNameMsr = "cbm_mscbm_msr";

    /// <summary>
    /// EventHubNameCustomerSite
    /// </summary>
    public const string EventHubNameCustomerSite = "cbm_mscbm_customersite";

    /// <summary>
    /// EventHubNameAbnormality
    /// </summary>
    public const string EventHubNameAbnormality = "cbm_mscbm_summaryabnormality";

    /// <summary>
    /// EventHubNameEM
    /// </summary>
    public const string EventHubNameEM = "utportal_equipmentmonitoringservice_equipment";

    /// <summary>
    /// ConsumerList
    /// </summary>
    public static readonly IReadOnlyDictionary<string, (string, bool)> ConsumerJobList = new Dictionary<string, (string, bool)>
    {
        { EventHubNameEM, (EventHubUCP, false) },
        { EventHubNameFileProcessing, (EventHubCBM, false) },
        { EventHubNameHC, (EventHubCBM, true) },
        { EventHubNamePAP, (EventHubCBM, true) },
        { EventHubNameVHMS, (EventHubCBM, true) }
    };

    #endregion

    #region vhms

    /// <summary>
    /// DataTypeCode
    /// </summary>
    public readonly record struct VHMSDataTypeCode
    {
        /// <summary>
        /// ChasisTrend
        /// </summary>
        public const string ChasisTrend = "86";

        /// <summary>
        /// Fault
        /// </summary>
        public const string Fault = "10";

        /// <summary>
        /// Payload
        /// </summary>
        public const string Payload = "A2";

        /// <summary>
        /// Transmission
        /// </summary>
        public const string Transmission = "83";

        /// <summary>
        /// Trend
        /// </summary>
        public const string Trend = "40";
    }

    /// <summary>
    /// VHMSFileName
    /// </summary>
    public readonly record struct VHMSFileName
    {
        /// <summary>
        /// ChasisTrend
        /// </summary>
        public const string ChasisTrend = "chas_trend0";

        /// <summary>
        /// Fault
        /// </summary>
        public const string Fault = "fault0";

        /// <summary>
        /// Payload
        /// </summary>
        public const string Payload = "pldcycn23";

        /// <summary>
        /// Transmission
        /// </summary>
        public const string Transmission = "tm_sft0";

        /// <summary>
        /// Trend
        /// </summary>
        public const string Trend = "trend0";
    }

    /// <summary>
    /// VHMSFileNameWithExtension
    /// </summary>
    public readonly record struct VHMSFileNameWithExtension
    {
        /// <summary>
        /// ChasisTrend
        /// </summary>
        public const string ChasisTrend = $"{VHMSFileName.ChasisTrend}.csv";

        /// <summary>
        /// Fault
        /// </summary>
        public const string Fault = $"{VHMSFileName.Fault}.csv";

        /// <summary>
        /// Payload
        /// </summary>
        public const string Payload = $"{VHMSFileName.Payload}.csv";

        /// <summary>
        /// Transmission
        /// </summary>
        public const string Transmission = $"{VHMSFileName.Transmission}.csv";

        /// <summary>
        /// Trend
        /// </summary>
        public const string Trend = $"{VHMSFileName.Trend}.csv";
    }

    /// <summary>
    /// VHMSHeaders
    /// </summary>
    public readonly record struct VHMSHeaders
    {
        /// <summary>
        /// Calendar
        /// </summary>
        public const string Calendar = "Calendar";

        /// <summary>
        /// SMR
        /// </summary>
        public const string SMR = "SMR";
    }

    #endregion

    #region  dashboard

    /// <summary>
    /// DateNotUpdateInDays
    /// </summary>
    public const byte DateNotUpdateInDays = 14;

    /// <summary>
    /// ComponentHD
    /// </summary>
    public static readonly IReadOnlyList<(string, string)> ComponentHD = new List<(string, string)>
    {
        ("Engine Assy", "Engine Assy"),
        ("Transmission", "Transmission"),
        ("Final Drive", "Final Drive LH/RH"),
        ("Differential", "Differential")
    };

    /// <summary>
    /// ComponentPC
    /// </summary>
    public static readonly IReadOnlyList<(string, string)> ComponentPC = new List<(string, string)>
    {
        ("Engine Assy", "Engine Assy"),
        ("Swing Motor", "Swing Motor Front/Rear"),
        ("Final Drive", "Final Drive Left/Right"),
        ("Power Take Off", "PTO (Power Take Off)"),
        ("Hydraulic Pump", "Hydraulic Pump No1/2"),
    };

    /// <summary>
    /// OilStatus
    /// </summary>
    public readonly record struct OilStatus
    {
        /// <summary>
        /// EM
        /// </summary>
        public const string Good = "N";

        /// <summary>
        /// HC
        /// </summary>
        public const string Caution = "B";

        /// <summary>
        /// PAP
        /// </summary>
        public const string Critical = "C";

        /// <summary>
        /// VHMS
        /// </summary>
        public const string Severe = "D";
    }
    #endregion

    #region predictivemaintenance

    /// <summary>
    /// MachineLearningName
    /// </summary>
    public const string MachineLearningName = "MachineLearning";

    /// <summary>
    /// DefaultMLTotalDaysInclude
    /// </summary>
    public const byte DefaultMLTotalDaysInclude = 200;

    /// <summary>
    /// DefaultMLTimeoutInMinutes
    /// </summary>
    public const byte DefaultMLTimeoutInMinutes = 1;

    #endregion

    /// <summary>
    /// DefaultTotalMaxProcess
    /// </summary>
    public const byte DefaultTotalMaxProcess = 25;

    /// <summary>
    /// FormatDateFile
    /// </summary>
    public readonly record struct FormatDateFile
    {
        /// <summary>
        /// EM
        /// </summary>
        public const string EM = "MM/dd/yyyy HH:mm:ss";

        /// <summary>
        /// HC
        /// </summary>
        public const string HC = "MM/dd/yyyy HH:mm:ss";

        /// <summary>
        /// PAP
        /// </summary>
        public const string PAP = "yyyy-MM-dd";

        /// <summary>
        /// VHMS
        /// </summary>
        public const string VHMS = "MM/dd/yyyy HH:mm:ss";
    }

    /// <summary>
    /// DataType
    /// </summary>
    public readonly record struct DataType
    {
        /// <summary>
        /// EM
        /// </summary>
        public const string EM = "EM";

        /// <summary>
        /// HC
        /// </summary>
        public const string HC = "HC";

        /// <summary>
        /// PAP
        /// </summary>
        public const string PAP = "PAP";

        /// <summary>
        /// VHMS
        /// </summary>
        public const string VHMS = "VHMS";
    }

    /// <summary>
    /// File Extensions
    /// </summary>
    public static readonly IReadOnlyList<string> FileExtensions = new List<string>
    {
        "csv",
        "xls",
        "xlsx"
    };
}