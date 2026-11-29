// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.ServiceModel;

namespace Autofac.Multitenant.Wcf.Specification.Test;

public class ServiceImplementationDataTests
{
    [ServiceContract]
    public interface IServiceContract
    {
        // Has to be public or Castle.DynamicProxy can't make a proxy.
        [OperationContract]
        void MethodToProxy();
    }

    private class ServiceImplementation : IServiceContract
    {
        public bool ProxyMethodCalled
        {
            get; set;
        }

        public void MethodToProxy()
        {
            this.ProxyMethodCalled = true;
        }
    }

    [Fact]
    public void GetServiceImplementationDataReturnsDataBasedOnProxy()
    {
        var provider = new MultitenantServiceImplementationDataProvider();
        var data = provider.GetServiceImplementationData(typeof(IServiceContract).AssemblyQualifiedName);
        Assert.Equal(typeof(IServiceContract).AssemblyQualifiedName, data.ConstructorString);
        Assert.NotNull(data.ServiceTypeToHost);
        Assert.Single(data.ServiceTypeToHost.FindInterfaces((f, o) => f == (Type)o, typeof(IServiceContract)));
    }

    [Fact]
    public void GetServiceImplementationDataResolverResolvesImplementationThroughProxy()
    {
        var builder = new ContainerBuilder();
        var implementation = new ServiceImplementation();
        builder.RegisterInstance(implementation).As<IServiceContract>();
        var container = builder.Build();
        var provider = new MultitenantServiceImplementationDataProvider();
        var data = provider.GetServiceImplementationData(typeof(IServiceContract).AssemblyQualifiedName);
        Assert.NotNull(data.ImplementationResolver);
        var resolved = data.ImplementationResolver(container.BeginLifetimeScope());
        Assert.NotNull(resolved);
        ((IServiceContract)resolved).MethodToProxy();
        Assert.True(implementation.ProxyMethodCalled);
    }
}
