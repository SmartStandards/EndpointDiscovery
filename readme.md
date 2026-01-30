# SmartStandards AddressResolving 

Note: This Respo **WAS MOVED** from '[KornSW](https://github.com/KornSW?tab=repositories)/**KswServiceRegistry**' to '[SmartStandards](https://github.com/SmartStandards/AddressRessolving)/**AddressResolving**'...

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