using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace System.Web.UJMW.SelfAnnouncement {

  [Route(Route)]
  [ApiExplorerSettings(GroupName = ApiGroupName)]
  [AllowAnonymous]
  internal class ApiCatalogController : Controller {

    /// <summary>
    ///  An official standardized well-known URI for service endpoint metadata:
    ///  <see href="https://www.iana.org/assignments/well-known-uris/well-known-uris.xhtml">RFC 5785</see>('.well-known')
    ///  <see href="https://datatracker.ietf.org/doc/html/rfc9727">RFC 9727</see>('api-catalog'),
    /// </summary>
    public const string Route = ".well-known/api-catalog";
    public const string ApiGroupName = "Metadata (.well-known)";

    private ApiCatalogService _Service;

    public ApiCatalogController(
      ApiCatalogService service,
      IApiDescriptionGroupCollectionProvider apiDescriptionGroupCollectionProvider
    ) {
      _Service = service;
      _Service.Initialize(apiDescriptionGroupCollectionProvider);
    }

    [HttpGet(), Produces("application/json")]
    public IActionResult GetCatalog() {

      if (!_Service.IsInitialized) {
        return NoContent();
      }

      LinksetEntry[] linkset = _Service.GetLinkset();

      return Ok(
        new {
          linkset = linkset
        }
      );
    
    }

    [HttpGet("{linkSection}/{urn}")]
    public IActionResult GetHostedContent(
      [FromRoute(Name = "linkSection")] string linkSection,
      [FromRoute(Name = "urn")] string urn
    ) {

      if (!_Service.IsInitialized) {
        return NoContent();
      }

      if (_Service.TryGetHostedContent(
        linkSection, urn, 
        out string content, out string contentType
      )) {

        return new ContentResult() {
          Content = content,
          ContentType = contentType,
          StatusCode = StatusCodes.Status200OK
        };

      }
      else {
        return NotFound();
      }

    }

  }

}
