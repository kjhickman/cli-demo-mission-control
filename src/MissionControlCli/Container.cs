using System;
using Jab;
using MissionControlCli.Services;

namespace MissionControlCli;

[ServiceProvider]
[Singleton(typeof(ITelemetryService), typeof(TelemetryService))]
internal partial class Container : IServiceProvider;
