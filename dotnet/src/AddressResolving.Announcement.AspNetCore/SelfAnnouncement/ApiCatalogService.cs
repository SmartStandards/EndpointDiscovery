using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace System.Web.UJMW.SelfAnnouncement {




  public interface IApiCatalogServiceSetup {

    void RegisterLinksetEntry(LinksetEntry entry);
    void RegisterLinksetEntry(string urn, Action<LinksetEntrySetup> entrySetup);
  }




  public sealed class LinksetEntrySetup {

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private ApiCatalogService _CatalogService;

    [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
    private LinksetEntry _Entry;

    internal LinksetEntrySetup(ApiCatalogService catalogService, LinksetEntry entry) {
      _CatalogService = catalogService;
      _Entry = entry;
    }

    public void HasDocUrl(string href, string contentType = "text/html") {
      _Entry.ServiceDoc = new[] {
        new ServiceDocLinkEntry { Href = href, Type = contentType } 
      };
    }

  }





  public class ApiCatalogService : IApiCatalogServiceSetup {

    private IApiDescriptionGroupCollectionProvider _ApiDescriptionGroupCollectionProvider = null;

    #region " Setup (private impl. of 'IApiCatalogServiceSetup') "

    private List<Action<Action<LinksetEntry>>> _LinksetEntryRegistrationMethods = new();

    void IApiCatalogServiceSetup.RegisterLinksetEntry(LinksetEntry entry) {
      this.AlredyInitializedGuard();
      _LinksetEntryRegistrationMethods.Add((append) => append(entry));
    }

    void IApiCatalogServiceSetup.RegisterLinksetEntry(string urn, Action<LinksetEntrySetup> entrySetup) {
      this.AlredyInitializedGuard();
      _LinksetEntryRegistrationMethods.Add((append) => {
        LinksetEntry entry = new();
        entry.Anchor = urn;
        entrySetup(new LinksetEntrySetup(this, entry));
        append(entry);
      });
    }



    void IApiCatalogServiceSetup.AddUrnResolver(Func<Type,string> resolver) {






      //wird inter nverkettet, der letzte wird zuerst gefragt!!

      //wenn antwort "" oder null, dann gehts intern weiter


      

    }

    void IApiCatalogServiceSetup.RegisterLinksetEntryForController(
      Type controllerType, Action<LinksetEntrySetup> entrySetup
    ) { 
    
    
    
    
    
    }















    #endregion

    #region " Initialization "

    public ApiCatalogService() {
    }

    internal void Initialize(
      IApiDescriptionGroupCollectionProvider apiDescriptionGroupCollectionProvider
    ) {

      _ApiDescriptionGroupCollectionProvider = apiDescriptionGroupCollectionProvider;

      List<LinksetEntry> linkset = new();
      foreach (Action<Action<LinksetEntry>> registrationMethod in _LinksetEntryRegistrationMethods) {
        registrationMethod(linkset.Add);
      }
      _Linkset = linkset.ToArray();
    }

    private LinksetEntry[] _Linkset = null;

    public bool IsInitialized {
      get {
        return _ApiDescriptionGroupCollectionProvider != null;
      }
    }

    private void AlredyInitializedGuard() {
      if (this.IsInitialized) {
        throw new InvalidOperationException(
          "ApiCatalogService is already initialized. Cannot modify the Linkset anymore."
        );
      }
    }

    #endregion

    #region " Consume "

    public LinksetEntry[] GetLinkset() {

      if(!this.IsInitialized) {
        throw new InvalidOperationException(
          "ApiCatalogService is not initialized yet. Please call 'Initialize' first."
        );
      }

      return _Linkset;  
    }

    public bool TryGetHostedContent(
      string linkSection, string urn,
      out string content, out string contentType
    ) {

      if (!this.IsInitialized) {
        throw new InvalidOperationException(
          "ApiCatalogService is not initialized yet. Please call 'Initialize' first."
        );
      }






    }

    #endregion

  }


















  public class LinksetEntry {

    public LinksetEntry() {
    }

    public LinksetEntry(
      string anchorUrn,
      string itemHref,
      string serviceDescHref, 
      string serviceDocHref,
      string serviceMetaHref,
      string statusHref
    ) {

      Anchor = anchorUrn;
      Item = new[] { new ItemLinkEntry { Href = itemHref } };
      ServiceDesc = new[] { new ServiceDescLinkEntry { Href = serviceDescHref } };
      ServiceDoc = new[] { new ServiceDocLinkEntry { Href = serviceDocHref } };
      ServiceMeta = new[] { new ServiceMetaLinkEntry { Href = serviceMetaHref } };
      Status = new[] { new StatusLinkEntry { Href = statusHref } };

    }

    /// <summary>
    /// an 'urn', which can be an (potentially not-callable) url or
    /// just an resouce identifier, like this:
    ///  'urn:anycompany:subnamespace:alias' or
    ///  'urn:ujmw:OriginNamespace.OriginInterfacename[:v2[.0.0]]'
    /// </summary>
    [JsonPropertyName("anchor")]
    public string Anchor { get; set; }

    /// <summary>
    /// <see href="https://datatracker.ietf.org/doc/html/rfc9727">RFC 9727</see> (Chapter 5.1)
    /// </summary>
    [JsonPropertyName("item")]
    public ItemLinkEntry[] Item { get; set; }

    [JsonPropertyName("service-desc")]
    public ServiceDescLinkEntry[] ServiceDesc { get; set; }

    [JsonPropertyName("service-doc")]
    public ServiceDocLinkEntry[] ServiceDoc { get; set; }

    [JsonPropertyName("service-meta")]
    public ServiceMetaLinkEntry[] ServiceMeta { get; set; }

    [JsonPropertyName("status")]
    public StatusLinkEntry[] Status { get; set; }

  }

  /// <summary>
  /// <see href="https://datatracker.ietf.org/doc/html/rfc9727">RFC 9727</see> (Chapter 5.1)
  /// </summary>
  public class ItemLinkEntry {

    /// <summary>
    /// A concrete Endpoint-URL where the API can be accessed
    /// </summary>
    [JsonPropertyName("href")]
    public string Href { get; set; } = "";

  }

  public class ServiceDescLinkEntry {

    /// <summary>
    /// URL where the Service-Description (OpenAPI/Swagger) can be accessed
    /// </summary>
    [JsonPropertyName("href")]
    public string Href { get; set; } = "";

    /// <summary>
    /// Content-Type which will be retuned when accessing the given URL...
    /// (usually 'application/vnd.oai.openapi+json')
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "application/vnd.oai.openapi+json";


  }

  public class ServiceDocLinkEntry {

    /// <summary>
    /// URL where the Service-Documentation (human readable) can be accessed
    /// </summary>
    [JsonPropertyName("href")]
    public string Href { get; set; } = "";

    /// <summary>
    /// Content-Type which will be retuned when accessing the given URL...
    /// (usually 'text/html')
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "text/html";

  }

  public class ServiceMetaLinkEntry {

    /// <summary>
    /// URL where the Service-Metadata can be accessed
    /// </summary>
    [JsonPropertyName("href")]
    public string Href { get; set; } = "";

    /// <summary>
    /// Content-Type which will be retuned when accessing the given URL...
    /// (usually 'application/json')
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "application/json";

  }

  public class StatusLinkEntry {

    /// <summary>
    /// URL where some status information can be accessed
    /// </summary>
    [JsonPropertyName("href")]
    public string Href { get; set; } = "";

    /// <summary>
    /// Content-Type which will be retuned when accessing the given URL...
    /// (usually 'application/json')
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "application/json";

  }













}
