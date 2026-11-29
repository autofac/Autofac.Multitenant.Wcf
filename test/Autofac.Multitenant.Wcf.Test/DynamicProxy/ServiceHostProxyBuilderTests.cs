// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Multitenant.Wcf.DynamicProxy;

namespace Autofac.Multitenant.Wcf.Test.DynamicProxy;

public class ServiceHostProxyBuilderTests
{
    private class PrivateType
    {
    }

    public class GenericType<T>
    {
    }

    [Fact]
    public void CreateWcfProxyType_NullTypeToProxy()
    {
        var builder = new ServiceHostProxyBuilder();
        Assert.Throws<ArgumentNullException>(() => builder.CreateWcfProxyType(null!));
    }

    [Fact]
    public void CreateWcfProxyType_TypeIsGeneric()
    {
        var builder = new ServiceHostProxyBuilder();
        Assert.Throws<ArgumentException>(() => builder.CreateWcfProxyType(typeof(GenericType<>)));
    }

    [Fact]
    public void CreateWcfProxyType_TypeNotAccessible()
    {
        var builder = new ServiceHostProxyBuilder();
        Assert.Throws<ArgumentException>(() => builder.CreateWcfProxyType(typeof(PrivateType)));
    }
}
