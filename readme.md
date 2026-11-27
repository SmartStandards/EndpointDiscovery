# SmartStandards EndpointDiscovery

Note: This Respo **WAS MOVED** from '[KornSW](https://github.com/KornSW?tab=repositories)/**KswServiceRegistry**' to '[SmartStandards](https://github.com/SmartStandards/AddressRessolving)/**EndpointDiscovery**'...

---

 • [Change Log](./doc/changelog.md)



## Solution Approach of a 'ServiceRegistry'

Modern distributed systems rely on dynamic service discovery to route traffic, scale horizontally, and recover from failures automatically. In complex infrastructures, services frequently appear and disappear, run in multiple environments, and expose different endpoints depending on health, load, or topology.

Traditional registry-based discovery mechanisms often struggle with:

- Keeping endpoint information accurate under frequent churn
- Handling outages and partial failures gracefully
- Representing hierarchical or zoned infrastructure layouts
- Minimizing operational overhead and runtime footprint
- Integrating naturally with platform-specific ecosystems



This project provides a lightweight, subscription-driven service discovery system designed for high-churn environments and hierarchical deployments. Instead of relying solely on push-based registration, services and consumers establish monitored subscriptions that allow the registry to continuously verify which endpoints are actually available at any given moment.

The system is built to:

- Model tree-structured infrastructure zones and environments
- Detect downtime quickly and react automatically
- Keep discovery data fresh through active monitoring
- Remain minimal in resource usage and operational complexity
- Offer first-class developer experience, especially within the .NET ecosystem



## How This Differs from Netflix Eureka

While [Netflix Eureka](https://github.com/Netflix/eureka) pioneered service discovery in cloud-native systems, this project deliberately takes a different architectural approach and focuses on modern operational needs and developer ergonomics.

Key differences include:

### Hierarchical Infrastructure Zones

Unlike Eureka’s primarily flat region/availability-zone model, this system natively supports tree-shaped infrastructure topologies. Environments can be structured into nested zones — such as global → region → cluster → rack → node — allowing routing and policy decisions to follow real-world deployment layouts more closely.

### Subscription-Driven Discovery Instead of Pure Push Registration

Rather than depending exclusively on services pushing their presence into the registry, discovery here is driven by initiated subscriptions:

- Consumers subscribe to logical services or zones
- The registry actively monitors subscribed endpoints
- Availability is continuously re-evaluated
- Stale or unreachable instances are removed automatically

This allows the registry to maintain a far more accurate view of what is truly reachable, rather than trusting last-seen heartbeats alone.

### Built-in Downtime Handling and Endpoint Validation

Endpoint health and reachability are treated as first-class concepts. The registry repeatedly probes subscribed services and can:

- Detect outages quickly
- Suppress unavailable endpoints
- Reintroduce instances once they recover
- Avoid routing clients toward unhealthy nodes

This results in stronger resilience during partial failures or rolling deployments.

### Lightweight and Operationally Minimal

The entire system is designed to be significantly more lightweight than Eureka — in runtime footprint, configuration surface, and operational burden. It avoids heavyweight infrastructure dependencies and focuses on simple protocols and fast startup times.

### First-Class .NET Ecosystem Support

Where Eureka historically centered around the Java ecosystem, this project ships with rich out-of-the-box tooling for .NET:

- Native client libraries
- Idiomatic APIs
- Hosting integrations
- Configuration providers
- Health-check and lifecycle hooks

The goal is to make service discovery feel natural and frictionless for .NET teams from day one, rather than an afterthought or community add-on.



















**FullyQualifiedEndpointName:** "UJMW:MyNamespace.IThisIsMyInterfaceName/1.2.333"

 

## UJMW: auf dem controller selbst per GET kommt json:

```json
{
  "api-catalog": "../.well-known/api-catalog", //PER HTTPGET ERREICHBAR, relativ zum akt ort, folgt RFC5785
  "ServiceEndpoints": [
    {
      "EndpointQualifyingName": "UJMW:UJMW.DemoWcfService.IChildService/5.4.0",
      "ApiGroupName": "Aggregation-Demo",
      /* CUSTOM EXTENSIONs (aus UJMW) */   IDic<s,s> befüllmethode im hook
      "UJMW.KnownMethods": [
        "GoToScool"
      ],
      /* CUSTOM EXTENSIONs (registrierbar) */
      "OriginName": "Name der Web-Applikation",
      "InfrastructureZone": "Foo/Bar/Baz",
    }
  ],  
  /* optional - vorgesehen für spätere version */
  "Swagger.DefinitionUrls": [],
  "Swagger.UiEntryUrl": ""
}
```

 

https://www.iana.org/assignments/well-known-uris/well-known-uris.xhtml

## Integrierbar in die "Portfolio.json", aber auch erreichbar von außen über "/.well-known/endpoint-index" RFC5785

```json
{
  "ServiceEndpoints":{ //IMMER DIESE ZUS EBENE, DAMIT AUCH IN ANDERE JSON INTEGRIERBAR
      
    "./api/v1/xService-Custom.svc": [
        {
          "EndpointQualifyingName": "UJMW:UJMW.DemoWcfService.IChildService/5.4.0",
          "ApiGroupName": "Aggregation-Demo",
          /* CUSTOM EXTENSIONs (aus UJMW) */   IDic<s,s> befüllmethode im hook
          "UJMW.KnownMethods": [
            "GoToScool"
          ],
          /* CUSTOM EXTENSIONs (registriebar) */
          "OriginName": "Name der Web-Applikation",
          "InfrastructureZone": "Foo/Bar/Baz",
        }
      ],       
      "./api/v1/zusammengefassteControllerUrk.svc": [
        {
          "EndpointQualifyingName": "UJMW:UJMW.DemoWcfService.IChildService/5.4.0",
          "ApiGroupName": "Aggregation-Demo",
          /* CUSTOM EXTENSIONs (aus UJMW) */   IDic<s,s> befüllmethode im hook
          "UJMW.KnownMethods": [
            "GoToScool"
          ],
          /* CUSTOM EXTENSIONs (registriebar) */
          "OriginName": "Name der Web-Applikation",
          "InfrastructureZone": "Foo/Bar/Baz",
        }
      ],
}

```

 

neu nach [RFC-9727 'api-catalog'](https://datatracker.ietf.org/doc/html/rfc9727)

```json
{
  "linkset": [
    {
      "anchor": "urn:ujmw:CONTRACTb:v1",            muss urn sein, aber nicht aufrufbar
      "service": [
      {
        "href": "https://api.example.com/api/v1"   <<<<< DIE URL
      }
      "service-desc": [
        {
          "href": "https://api.example.com/identity/v1/openapi.json",
          "type": "application/vnd.oai.openapi+json"
        }
      ],
      "service-doc": [
        {
          "href": "https://docs.example.com/identity/v1",
          "type": "text/html"
        }
      ],
      "service-meta": [
        {
          "href": "https://api.example.com/.well-known/ujmw/identity-v1.json",
          "type": "application/json"
        }
      ],
      "status": [
        {
          "href": "https://api.example.com/identity/v1/status",
          "type": "application/json"
        }
      ]
    },
    {
      "anchor": "urn:ujmw:CONTRACTb:v1",
      "service-desc": [
        {
          "href": "https://api.example.com/orders/v1/openapi.json",
          "type": "application/vnd.oai.openapi+json"
        }
      ],
      "service-doc": [
        {
          "href": "https://docs.example.com/orders/v1",
          "type": "text/html"
        }
      ],
      "service-meta": [
        {
          "href": "https://api.example.com/.well-known/ujmw/orders-v1.json",
          "type": "application/json"
        }
      ],
      "status": [
        {
          "href": "https://api.example.com/orders/v1/status",
          "type": "application/json"
        }
      ]
    }
  ]
}
```

**wir erweitern für registry den konsum  um filter:   /.well-known/api-catalog?meta.zone=a/b   oder ?   anchor=a:dd:dd  als filter   **





```json
dd{   komolett selbst!!!!
   
   hier zone und alles was bwir brauchen
   
   = GET auf controller
   +link   "api-catalog"
   
   
   
  "envelope": {
    "id": "urn:ujmw:json-envelope:v1",
    "name": "UJMW JSON Envelope",
    "version": "1.0",
    "required": true,
    "mediaType": "application/json",
    "specification": "https://docs.example.com/ujmw/json-envelope/v1"
  }
}
```



```json
{
  "status": "ok",        ok/degraded/down    ODER   pass/fail/warn       "UP"
  "version": "1.2.3",
  "uptime": 123456,
 "releaseId": "2026-05-05",
  "checks": {
    "database": {
      "status": "ok",
      "responseTimeMs": 12
 "latencyMs": 12
    },
    "redis": {
      "status": "degraded",
      "responseTimeMs": 120
    }
  }
}
```



Umgekehrt an registry 2 getrennte Endpunkte

   

​    A:

​           **GetServiceUrls**(endpointType, zone, zoneMatching=0)   0=FindWithWidening;1=FindExact;2=AggregateUp;3=AggregateDown

​                   Array aus { url, zone}

 

  B (Managemnt wia FUSE):  ORIgin isT die EniTÄTT

  C Announce:

**ImportIndexFrom**("Meine INDEX-URL",  ["AuthHeaderForCallback"])    

* BearerCallback-> wenn man den eigenen idex tatsächlich GESICHERT HAT!!!!

* StartIndexSubscribtionFrom("Meine iNDESX UER",  ["AuthHeaderForCallback"])  -> secretSubscriptionToken    

*   IDEMPORTENT, für re-aktivierung oder auch um neue bearer tokens anzunehmen      

* bestehendes wird erst überschrieben wenn direkter-pull synchon geklappt hat ; 

* bei erfolg gibts imemr ein neues subscriptiontoken.

* komplett diskriminiert PRO index-url!!!
* asp-convenience muss die worker-technologie nutzen!!!
* subscription-komponenete in eigener registry nutzbar!



​           **DelteIndexSubscribtionFrom**("Meine iNDESX UER", "secretSubscriptionToken") 



​          **SuspendIndexSubscribtionFrom**(stopExposingUrls, estimatedUntil, autoReactivate bool )   lade nicht mehr , doch vergiss mich nicht ganze

 

 

* **KOMPLETT NEUE, SAUBERE KOMPONENTE FÜR ASP, die ALLE ENDPUNKTE "Sammeln" kann + eigene über die startup -> GGF  in Signautr-Partnerschaft mit UJMW**

 

 

