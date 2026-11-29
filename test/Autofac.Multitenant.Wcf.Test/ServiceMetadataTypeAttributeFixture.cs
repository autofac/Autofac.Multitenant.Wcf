// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Multitenant.Wcf.Test;

public class ServiceMetadataTypeAttributeFixture
{
    [Fact]
    public void Ctor_NullType()
    {
        Assert.Throws<ArgumentNullException>(() => new ServiceMetadataTypeAttribute(null!));
    }
}
