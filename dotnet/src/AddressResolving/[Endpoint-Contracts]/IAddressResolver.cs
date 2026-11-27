using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Threading.Tasks;

namespace AddressResolving {


  public static class EndpointTypeExpression {

    public string Http() {

    }

    public string Ujmw() {

    }

    public string SqlSchema() {

    }

    public string UShellModule() {

    }

    public string FileSystem() {

    }

    public string OAuth2() {

    }

  }

  DER CAHCE HIERFÜR:

  public interface IAddressResolver {

    /// <summary>
    /// Gets endpoint addresses/URLs for the specified endpoint type and zone. 
    /// </summary>
    /// <param name="endpointType">
    /// The type of the endpoint (like 'UJMW:SmartStandards.Logging.ILoggingSink/4.1.0')
    /// NOTE: the version (as '/4.1.0' in the given sample) is an optional part. It will help
    /// the resolver to find compatible endpoint, but you shoud be aware, that you cannot be shure,
    /// not to get a newer compatible version. A bit of flexibility the the resolvers concrete
    /// implementation should be allowed, as long as it respects the compatibility rules
    /// (e.g., major version must match, minor version can be higher but not lower, etc.).
    /// </param>
    /// <param name="infrastructureZone">
    /// The infrastructure-zone for which to retrieve the endpoint addresses/URLs.
    /// NOTE: uses a zoneMatching behaviour called 'FindWithWidening'
    /// (does a fallback to parent zones, but only if the no endpoint was found)
    /// E.g., if zone is "/a/b/c", it should also look in "/a/b", "/a", and "/".
    /// For more control please consider to use functionality as declared by 'IExtendedAddressResolver'
    /// </param>
    /// <returns>
    /// An array of endpoint addresses/URLs, sorted by relevance (load/idle-state and/or availability).
    /// If some addresses/URLs are currently unavailable, but at least one is available, 
    /// the unavailable endpoints can be excluded from the array
    /// (officially allowed behaviour, depending on the concrete implementation).
    /// If endpoints are found, an empty array should be returned, nerver null.
    /// </returns>
    string[] GetEndpointAddresses(string endpointType, string infrastructureZone = "/");

  }

  public interface IExtendedAddressResolver : IAddressResolver {

    /// <summary>
    /// Gets endpoint information (including addresses/URLs) for the specified endpoint type and zone.
    /// </summary>
    /// <param name="endpointType">
    /// The type of the endpoint (like 'UJMW:SmartStandards.Logging.ILoggingSink/4.1.0')
    /// NOTE: the version (as '/4.1.0' in the given sample) is an optional part. It will help
    /// the resolver to find compatible endpoint, but you shoud be aware, that you cannot be shure,
    /// not to get a newer compatible version. A bit of flexibility the the resolvers concrete
    /// implementation should be allowed, as long as it respects the compatibility rules
    /// (e.g., major version must match, minor version can be higher but not lower, etc.).
    /// </param>
    /// <param name="infrastructureZone">
    /// The infrastructure-zone for which to retrieve the endpoint addresses/URLs.
    /// See also the 'zoneMatching' parameter for more control over the zone-matching behaviour.
    /// </param>
    /// <param name="zoneMatching">
    /// 0: FindWithWidening (does a fallback to parent zones, but only if the no endpoint was found) /
    /// 1: FindExact (require an exact match of the given infrastructureZone - no recursion) /
    /// 2: AggregateUp (return an aggregation of all endpoints from the given zone and parent zones) /
    /// 3: AggregateDown (return an aggregation of all endpoints from the given zone and child zones)
    /// </param>
    /// <param name="limit"></param>
    /// <param name="skip"></param>
    /// <returns>
    /// An array of EndpointInfo objects, sorted by infrastructureZone.
    /// Regardless of their AvailabilityState
    /// </returns>
    EndpointInfo[] GetEndpointInfo(
      string endpointType,
      string infrastructureZone,
      int zoneMatching = 0,
      int limit = 500, 
      int skip = 0
    );

  }

  [DebuggerDisplay("{EndpointType} -> {Address}")]
  public class  EndpointInfo {

    /// <summary>
    /// The type of the endpoint (like 'UJMW:SmartStandards.Logging.ILoggingSink/4.1.0')
    /// NOTE: the version (as '/4.1.0' in the given sample) is an optional part.
    /// </summary>
    public string EndpointType { get; set; }

    /// <summary>
    /// The address/URL of the endpoint.
    /// </summary>
    public string Address { get; set; }

    /// <summary>
    /// The infrastructure zone for which the endpoint is registered.
    /// </summary>
    public string InfrastructureZone { get; set; }

    /// <summary>
    ///  -2: not responding /
    ///  -1: set offline (planned maintainance) /
    ///   0: online (idle) /
    ///  >0: online (value represents the current load)
    /// </summary>
    public int AvailabilityState { get; set; }

    /// <summary>
    /// Optional additional information about the endpoint's origin, e.g., 
    /// the source of the announcement or the resolver's decision process.
    /// Usually this is a name or root-adress of the announcing party - maybe
    /// a concrete web-API application instance...
    /// </summary>
    public string HostingOriginName { get; set; }

    public DateTime LastUpdateUtc { get; set; }

  }

}
