using System;
using System.Collections.Generic;
using System.Data.Fuse;
using System.IO;
using System.Linq;
using System.Net;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace AddressResolving {

  public class CatalogService :
    IAddressResolver, IAddressAnnouncementEndpoint, IRepository<EndPoint,long>
  { 




    // VOLLE PERSISTENZ ÜBER FUSE-JSONDB!!!!
    //      kein switchzu inmemeory,
    //      keine superiorregistry
    //      keine email notifications




  }

}
