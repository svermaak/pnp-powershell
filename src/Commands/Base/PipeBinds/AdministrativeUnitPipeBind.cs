using PnP.PowerShell.Commands.Model.AzureAD;
using PnP.PowerShell.Commands.Model.Graph;
using PnP.PowerShell.Commands.Utilities.REST;
using System;
using System.Linq;
using System.Management.Automation;
using System.Net;

namespace PnP.PowerShell.Commands.Base.PipeBinds
{
    /// <summary>
    /// Allows an Entra ID administrative unit to be passed in by its id, its display name or as an instance
    /// </summary>
    public class AdministrativeUnitPipeBind
    {
        private readonly AdministrativeUnit _administrativeUnit;
        private readonly Guid _id;
        private readonly string _displayName;

        public AdministrativeUnitPipeBind()
        {
        }

        public AdministrativeUnitPipeBind(AdministrativeUnit administrativeUnit)
        {
            _administrativeUnit = administrativeUnit;
        }

        public AdministrativeUnitPipeBind(Guid id)
        {
            _id = id;
        }

        public AdministrativeUnitPipeBind(string input)
        {
            if (Guid.TryParse(input, out Guid id))
            {
                _id = id;
            }
            else
            {
                _displayName = input;
            }
        }

        /// <summary>
        /// Looks up the administrative unit through Microsoft Graph
        /// </summary>
        /// <param name="requestHelper">Helper to make the calls to Microsoft Graph with</param>
        /// <returns>The administrative unit</returns>
        /// <exception cref="PSArgumentException">Thrown if the administrative unit cannot be found or if its display name is not unique</exception>
        internal AdministrativeUnit GetAdministrativeUnit(ApiRequestHelper requestHelper)
        {
            if (_administrativeUnit?.Id != null)
            {
                return _administrativeUnit;
            }

            if (_id != Guid.Empty)
            {
                try
                {
                    return requestHelper.Get<AdministrativeUnit>($"v1.0/directory/administrativeUnits/{_id}")
                        ?? throw new PSArgumentException($"No administrative unit found with the id '{_id}'.", "AdministrativeUnit");
                }
                catch (GraphException e) when (e.HttpResponse?.StatusCode == HttpStatusCode.NotFound)
                {
                    throw new PSArgumentException($"No administrative unit found with the id '{_id}'.", "AdministrativeUnit");
                }
            }

            if (!string.IsNullOrWhiteSpace(_displayName))
            {
                var filterValue = WebUtility.UrlEncode(_displayName.Replace("'", "''"));
                var matches = requestHelper.GetResultCollection<AdministrativeUnit>($"v1.0/directory/administrativeUnits?$filter=displayName eq '{filterValue}'").ToList();

                return matches.Count switch
                {
                    0 => throw new PSArgumentException($"No administrative unit found with the display name '{_displayName}'.", "AdministrativeUnit"),
                    1 => matches[0],
                    _ => throw new PSArgumentException($"{matches.Count} administrative units have the display name '{_displayName}'. Provide the id of the administrative unit instead. Matching ids: {string.Join(", ", matches.Select(m => m.Id))}.", "AdministrativeUnit")
                };
            }

            throw new PSArgumentException("Provide the id or the display name of an administrative unit.", "AdministrativeUnit");
        }
    }
}
