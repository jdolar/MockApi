using System;
using System.Collections.Generic;

namespace MockApi.EndpointGenerator.Models;
internal class Meta
{
    internal List<MetaData> Data { get; set; } = [];
    internal DateTime Generated { get; } = DateTime.UtcNow;
}
