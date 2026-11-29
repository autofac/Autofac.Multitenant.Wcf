// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Multitenant.Wcf.Test;

public class MultitenantServiceImplementationDataProviderFixture
{
    [Fact]
    public void GetServiceImplementationData_ConstructorStringDoesNotResolveToType()
    {
        var provider = new MultitenantServiceImplementationDataProvider();
        Assert.Throws<InvalidOperationException>(() => provider.GetServiceImplementationData("This is not a type name."));
    }

    [Fact]
    public void GetServiceImplementationData_ConstructorStringDoesNotResolveToInterface()
    {
        var provider = new MultitenantServiceImplementationDataProvider();
        Assert.Throws<InvalidOperationException>(() => provider.GetServiceImplementationData(typeof(object).AssemblyQualifiedName));
    }

    [Fact]
    public void GetServiceImplementationData_ConstructorStringDoesNotResolveToServiceContract()
    {
        var provider = new MultitenantServiceImplementationDataProvider();
        Assert.Throws<InvalidOperationException>(() => provider.GetServiceImplementationData(typeof(INotAServiceContract).AssemblyQualifiedName));
    }

    [Fact]
    public void GetServiceImplementationData_EmptyConstructorString()
    {
        var provider = new MultitenantServiceImplementationDataProvider();
        Assert.Throws<ArgumentException>(() => provider.GetServiceImplementationData(""));
    }

    [Fact]
    public void GetServiceImplementationData_NullConstructorString()
    {
        var provider = new MultitenantServiceImplementationDataProvider();
        Assert.Throws<ArgumentNullException>(() => provider.GetServiceImplementationData(null!));
    }

    public interface INotAServiceContract
    {
        // Has to be public or Castle.DynamicProxy can't make a proxy.
    }
}
