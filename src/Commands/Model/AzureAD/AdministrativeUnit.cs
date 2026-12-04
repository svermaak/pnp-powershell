using System;
using System.Text.Json.Serialization;

namespace PnP.PowerShell.Commands.Model.AzureAD
{
    /// <summary>
    /// Defines an Entra ID administrative unit
    /// </summary>
    /// <seealso cref="https://learn.microsoft.com/graph/api/resources/administrativeunit"/>
    public class AdministrativeUnit
    {
        /// <summary>
        /// Unique identifier of the administrative unit
        /// </summary>
        [JsonPropertyName("id")]
        public Guid? Id { get; set; }

        /// <summary>
        /// Display name of the administrative unit
        /// </summary>
        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; }

        /// <summary>
        /// Description of the administrative unit
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Indicates if this is a restricted management administrative unit. Such an administrative unit can only contain users, devices and security groups.
        /// </summary>
        [JsonPropertyName("isMemberManagementRestricted")]
        public bool? IsMemberManagementRestricted { get; set; }
    }
}
