using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace AddressResolving {

  public interface IAddressAnnouncementEndpoint {



  // ImportIndex (INEX ALS STRUKTUR-MODEL)

    //**ImportIndexFrom** ("Meine INDEX-URL",  ["AuthHeaderForCallback"])    

    //- BearerCallback-> wenn man den eigenen idex tatsächlich GESICHERT HAT!!!!

    //- StartIndexSubscribtionFrom("Meine iNDESX UER",  ["AuthHeaderForCallback"])  -> secretSubscriptionToken    

    //- IDEMPORTENT, für re-aktivierung oder auch um neue bearer tokens anzunehmen      

    //- bestehendes wird erst überschrieben wenn direkter-pull synchon geklappt hat; 

    //- bei erfolg gibts imemr ein neues subscriptiontoken.

    //- komplett diskriminiert PRO index-url!!!
    //- asp-convenience muss die worker-technologie nutzen!!!
    //- subscription-komponenete in eigener registry nutzbar!



    //​           **DelteIndexSubscribtionFrom** ("Meine iNDESX UER", "secretSubscriptionToken") 



    //​          **SuspendIndexSubscribtionFrom** (stopExposingUrls, estimatedUntil, autoReactivate bool )   lade nicht mehr , doch vergiss mich nicht ganze





  }

}
