// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Multitenant.Wcf.Specification.Test;

public class ServiceMetadataTypeTests
{
    [Fact]
    public void ConstructorExposesMetadataClassType()
    {
        var attrib = new ServiceMetadataTypeAttribute(typeof(string));
        Assert.Equal(typeof(string), attrib.MetadataClassType);
    }
}
